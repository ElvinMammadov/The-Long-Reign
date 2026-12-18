using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace WarsOfTheNomads
{
    // The regional map as real relief. Heights and ground colours come from KhorasanRelief.bytes,
    // built by Tools/build_relief.py from public elevation data and NASA Blue Marble imagery. One world unit is one degree of
    // latitude; longitude is squeezed for the map's middle latitude; heights are exaggerated.
    internal sealed class RealmTerrain
    {
        public const float Lon0 = 38f, Lon1 = 68f, Lat0 = 29.5f, Lat1 = 43f;
        const float Squeeze = .804f, Lift = 20f / 111000f, Pitch = 55f, Near = 4.5f, Far = 14f, Skirt = .6f;
        const short Water = short.MinValue;
        readonly GameObject world; readonly Camera cam; readonly Mesh mesh, sea, woods; readonly Material mat;
        static readonly Color32 Sea = new Color32(126, 168, 173, 255);
        readonly int w, h; readonly short[] metres;
        Vector3 focus; float distance = 11f;
        public bool Moved { get; set; } = true;
        static float Width => (Lon1 - Lon0) * Squeeze;
        static float Depth => Lat1 - Lat0;

        // Every point of land belongs to the realm of its nearest holding. Each realm is edged with
        // a dark line and a band of its colour that fades inland; unruled land carries no colour.
        public RealmTerrain(Realm[] realms, (float lon, float lat, int realm)[] holdings)
        {
            var edge = new Color32(58, 44, 34, 255);
            var spot = new Vector2[holdings.Length]; var owner = new int[holdings.Length];
            for (int n = 0; n < holdings.Length; n++)
            {
                spot[n] = new Vector2((holdings[n].lon - Lon0) * Squeeze, holdings[n].lat - Lat0);
                owner[n] = realms[holdings[n].realm].Claimed ? holdings[n].realm : -1;
            }
            var data = Resources.Load<TextAsset>("KhorasanRelief").bytes;
            w = BitConverter.ToInt32(data, 0); h = BitConverter.ToInt32(data, 4);
            metres = new short[w * h];
            Buffer.BlockCopy(data, 8, metres, 0, metres.Length * 2);
            int rgb = 8 + metres.Length * 2;
            var trees = new ValleyMesh(); var random = new System.Random(1035);

            // A blurred water mask gives a smooth shoreline where the land dips under the flat sea.
            var wet = new float[w * h]; var pass = new float[w * h];
            for (int k = 0; k < wet.Length; k++) wet[k] = metres[k] == Water ? 1 : 0;
            for (int round = 0; round < 2; round++)
            {
                for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++)
                {
                    float sum = 0;
                    for (int v = -1; v <= 1; v++) for (int u = -1; u <= 1; u++) sum += wet[Mathf.Clamp(j + v, 0, h - 1) * w + Mathf.Clamp(i + u, 0, w - 1)];
                    pass[j * w + i] = sum / 9;
                }
                (wet, pass) = (pass, wet);
            }

            world = new GameObject("Regional relief");
            var vertices = new Vector3[w * h]; var colours = new Color32[w * h]; var normals = new Vector3[w * h];
            var light = new Vector3(-.5f, .7f, .5f).normalized;
            float dx = Width / (w - 1), dz = Depth / (h - 1);
            for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                int k = j * w + i; short m = metres[k];
                vertices[k] = new Vector3(i * dx, Mathf.Lerp(Land(i, j) * Lift + .004f, -.05f, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.3f, .7f, wet[k]))), j * dz);
                normals[k] = Vector3.up; // Shading is baked into the colours below.
                if (m == Water) { colours[k] = Sea; continue; }
                float slopeX = (Land(i + 1, j) - Land(i - 1, j)) * Lift / (2 * dx), slopeZ = (Land(i, j + 1) - Land(i, j - 1)) * Lift / (2 * dz);
                float shade = Mathf.Clamp(.5f + .68f * Vector3.Dot(new Vector3(-slopeX, 1, -slopeZ).normalized, light), .5f, 1.18f);
                float lon = Lon0 + i * (Lon1 - Lon0) / (w - 1), lat = Lat0 + j * Depth / (h - 1);
                // Satellite ground colour, lifted a little: the source is darker than a readable map.
                float r = data[rgb + k * 3], g = data[rgb + k * 3 + 1], b = data[rgb + k * 3 + 2];
                if (b > r + 8 && r < 70) { colours[k] = Sea; continue; } // Lakes.
                bool forest = g >= r + 2 && g > b + 14 && r + g + b < 205;
                var ground = new Color(r / 255f * 1.2f + .04f, g / 255f * 1.2f + .04f, b / 255f * 1.17f + .03f);
                if (forest) ground = Color.Lerp(ground, new Color32(74, 104, 58, 255), .55f);
                float snow = Mathf.InverseLerp(3000, 3600, m);
                // Distance to the nearest holding, and to the nearest holding of any other realm.
                var here = new Vector2(i * dx, j * dz); int mine = 0; float near = float.MaxValue;
                for (int n = 0; n < spot.Length; n++) { float d = (spot[n] - here).sqrMagnitude; if (d < near) { near = d; mine = n; } }
                float other = float.MaxValue;
                for (int n = 0; n < spot.Length; n++) if (owner[n] != owner[mine]) other = Mathf.Min(other, (spot[n] - here).sqrMagnitude);
                float inland = Mathf.Sqrt(other) - Mathf.Sqrt(near);
                if (owner[mine] >= 0) ground = Color.Lerp(ground, realms[owner[mine]].Tint, Mathf.Lerp(.4f, .1f, Mathf.SmoothStep(0, 1, inland / .55f)));
                ground = Color.Lerp(ground, edge, .8f * (1 - Mathf.SmoothStep(0, 1, inland / .17f)));
                var c = Color.Lerp(ground, new Color32(240, 238, 232, 255), snow) * shade;
                colours[k] = new Color(Mathf.Clamp01(c.r), Mathf.Clamp01(c.g), Mathf.Clamp01(c.b), 1);
                if (forest && wet[k] < .2f)
                    for (int n = 0; n < 2; n++)
                    {
                        float ox = ((float)random.NextDouble() - .5f) * dx, oz = ((float)random.NextDouble() - .5f) * dz, size = .7f + (float)random.NextDouble() * .6f;
                        var foot = vertices[k] + new Vector3(ox, -.004f, oz); var top = foot + Vector3.up * .05f * size; float wide = .019f * size;
                        Vector3 e = foot + new Vector3(wide, 0, -wide * .6f), wst = foot + new Vector3(-wide, 0, -wide * .6f), nth = foot + new Vector3(0, 0, wide);
                        uint lit = random.Next(2) == 0 ? 0x4f7440u : 0x5a7f47u;
                        trees.Triangle(wst, top, e, lit); trees.Triangle(wst, nth, top, 0x628a4eu); trees.Triangle(nth, e, top, 0x35522du);
                    }
            }
            var triangles = new int[(w - 1) * (h - 1) * 6];
            for (int j = 0, t = 0; j < h - 1; j++)
            for (int i = 0; i < w - 1; i++)
            {
                int a = j * w + i, b = a + w;
                triangles[t++] = a; triangles[t++] = b; triangles[t++] = b + 1;
                triangles[t++] = a; triangles[t++] = b + 1; triangles[t++] = a + 1;
            }
            mesh = new Mesh { name = "Regional relief", indexFormat = IndexFormat.UInt32 };
            mesh.SetVertices(vertices); mesh.SetNormals(normals); mesh.SetColors(colours); mesh.SetTriangles(triangles, 0); mesh.RecalculateBounds();
            mat = new Material(Resources.Load<Shader>("ValleyPaint"));
            world.AddComponent<MeshFilter>().sharedMesh = mesh;
            world.AddComponent<MeshRenderer>().sharedMaterial = mat;

            var owned = new System.Collections.Generic.List<Mesh>();
            trees.Bake(world.transform, "Woodland", mat, owned); woods = owned[0];
            var up = new Vector3[woods.vertexCount]; for (int k = 0; k < up.Length; k++) up[k] = Vector3.up; woods.SetNormals(up); // Tones are baked.

            sea = new Mesh { name = "Sea level" };
            sea.SetVertices(new[] { Vector3.zero, new Vector3(0, 0, Depth), new Vector3(Width, 0, Depth), new Vector3(Width, 0, 0) });
            sea.SetNormals(new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up }); sea.SetColors(new[] { Sea, Sea, Sea, Sea });
            sea.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0);
            var level = new GameObject("Sea level"); level.transform.SetParent(world.transform, false);
            level.AddComponent<MeshFilter>().sharedMesh = sea; level.AddComponent<MeshRenderer>().sharedMaterial = mat;

            var view = new GameObject("Relief camera"); view.transform.SetParent(world.transform, false);
            cam = view.AddComponent<Camera>();
            cam.depth = 10; cam.fieldOfView = 30; cam.nearClipPlane = .3f; cam.farClipPlane = 80;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color32(23, 59, 62, 255);
            cam.transform.rotation = Quaternion.Euler(Pitch, 0, 0);
            focus = Place(57.5f, 37.5f); focus.y = 0; Pose();
        }

        float Land(int i, int j) { short m = metres[Mathf.Clamp(j, 0, h - 1) * w + Mathf.Clamp(i, 0, w - 1)]; return m == Water ? 0 : m; }
        // World position of a place, standing on the relief.
        public Vector3 Place(float lon, float lat)
        {
            float fx = Mathf.Clamp01((lon - Lon0) / (Lon1 - Lon0)) * (w - 1), fz = Mathf.Clamp01((lat - Lat0) / Depth) * (h - 1);
            int i = Mathf.Min((int)fx, w - 2), j = Mathf.Min((int)fz, h - 2); float u = fx - i, v = fz - j;
            float m = Mathf.Lerp(Mathf.Lerp(Land(i, j), Land(i + 1, j), u), Mathf.Lerp(Land(i, j + 1), Land(i + 1, j + 1), u), v);
            return new Vector3((lon - Lon0) * Squeeze, m * Lift, lat - Lat0);
        }
        static Rect Full(VisualElement e) => e.panel.visualTree.worldBound;
        public Vector2 PanelPoint(VisualElement e, Vector3 point)
        {
            var full = Full(e); var v = cam.WorldToViewportPoint(point);
            return new Vector2(full.xMin + v.x * full.width, full.yMin + (1 - v.y) * full.height);
        }
        Vector3 Ground(VisualElement e, Vector2 panel)
        {
            var full = Full(e);
            var ray = cam.ViewportPointToRay(new Vector3((panel.x - full.xMin) / full.width, 1 - (panel.y - full.yMin) / full.height, 0));
            return ray.GetPoint((.15f - ray.origin.y) / ray.direction.y);
        }
        public void Pan(VisualElement e, Vector2 from, Vector2 to) { focus += Ground(e, from) - Ground(e, to); Pose(); }
        public void Zoom(float factor) { distance = Mathf.Clamp(distance * factor, Near, Far); Pose(); }
        void Pose()
        {
            // Keep the whole view on the land; Skirt keeps the raised southern edge's underside out of sight. The tilted camera sees further ahead than behind,
            // and widest along its far edge, so each limit comes from the matching edge ray.
            float pitch = Pitch * Mathf.Deg2Rad, half = cam.fieldOfView * .5f * Mathf.Deg2Rad, rise = Mathf.Sin(pitch);
            float ahead = distance * (rise / Mathf.Tan(pitch - half) - Mathf.Cos(pitch)), behind = distance * (Mathf.Cos(pitch) - rise / Mathf.Tan(pitch + half)) + Skirt;
            float side = Mathf.Min(Width * .5f, distance * rise / Mathf.Sin(pitch - half) * Mathf.Tan(half) * cam.aspect + Skirt * .5f);
            focus = new Vector3(Mathf.Clamp(focus.x, side, Width - side), 0, Mathf.Clamp(focus.z, behind, Mathf.Max(behind, Depth - ahead)));
            cam.transform.position = focus - cam.transform.forward * distance; Moved = true;
        }
        public void Show() { world.SetActive(true); Pose(); }
        public void Hide() => world.SetActive(false);
        public void Dispose() { UnityEngine.Object.Destroy(mesh); UnityEngine.Object.Destroy(sea); UnityEngine.Object.Destroy(woods); UnityEngine.Object.Destroy(mat); UnityEngine.Object.Destroy(world); }
    }
}
