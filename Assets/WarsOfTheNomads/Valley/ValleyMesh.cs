using System.Collections.Generic;
using UnityEngine;

namespace WarsOfTheNomads
{
    // Batch coloured facets into one mesh per static set or animated body part.
    internal sealed class ValleyMesh
    {
        readonly List<Vector3> vertices=new List<Vector3>(); readonly List<Color32> colors=new List<Color32>();
        public void Triangle(Vector3 a,Vector3 b,Vector3 c,uint color){vertices.Add(a);vertices.Add(b);vertices.Add(c); var tint=new Color32((byte)(color>>16),(byte)(color>>8),(byte)color,255);colors.Add(tint);colors.Add(tint);colors.Add(tint);}
        public void GroundFacet(Vector3 a,Vector3 b,Vector3 c,Color32 ca,Color32 cb,Color32 cc){vertices.Add(a);vertices.Add(b);vertices.Add(c);colors.Add(ca);colors.Add(cb);colors.Add(cc);}
        public void GroundGrid(int xmin,int xmax,int zmin,int zmax,int step,System.Func<int,int,Vector3> point,System.Func<Vector3,Color32> tint){
            int columns=(xmax-xmin)/step+1;
            var last=new (Vector3 p,Color32 c)[columns];var next=new (Vector3 p,Color32 c)[columns];
            for(int z=zmin;z<=zmax;z+=step){
                for(int i=0;i<columns;i++){var p=point(xmin+i*step,z);next[i]=(p,tint(p));}
                if(z!=zmin)for(int i=0;i<columns-1;i++){var a=last[i];var b=next[i];var c=next[i+1];var d=last[i+1];GroundFacet(a.p,b.p,c.p,a.c,b.c,c.c);GroundFacet(a.p,c.p,d.p,a.c,c.c,d.c);}
                (last,next)=(next,last);
            }
        }
        public void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,uint color){Triangle(a,b,c,color);Triangle(a,c,d,color);}
        // A tapered polygon, or an oval for narrow bands, limbs, hills and felt roofs.
        public void Ring(Vector3 p,float rx,float rz,float top,float height,uint col,int n=10,float lean=0){
            Vector3 a=p+new Vector3(rx,0,0), cap=p+new Vector3(0,height,lean), b=cap+new Vector3(rx*top,0,0);
            for(int j=1;j<=n;j++){float t=j*2*Mathf.PI/n; var d=p+new Vector3(rx*Mathf.Cos(t),0,rz*Mathf.Sin(t));var e=cap+(d-p)*top;
                Quad(a,b,e,d,col);if(top>0)Triangle(cap,e,b,col);a=d;b=e;}
        }
        public void Solid(Vector3 p,Vector3 scale,uint col,float lean=0){Ring(p,scale.x*.48f,scale.z*.48f,1.05f,scale.y*.55f,col,8,lean*.5f);Ring(p+new Vector3(0,scale.y*.55f,lean*.5f),scale.x*.504f,scale.z*.504f,.52f,scale.y*.45f,col,8,lean*.5f);}
        // A four-sided stroke between two model-space points, for trim and narrow silhouettes.
        public void Stroke(Vector3 a,Vector3 b,float radius,uint color){var v=(b-a).normalized;var side=Vector3.Cross(v,Mathf.Abs(v.y)>.9f?Vector3.forward:Vector3.up).normalized*radius;var front=Vector3.Cross(v,side);Quad(a+side,b+side,b+front,a+front,color);Quad(a+front,b+front,b-side,a-side,color);Quad(a-side,b-side,b-front,a-front,color);Quad(a-front,b-front,b+side,a+side,color);}
        public void Box(Vector3 p,Vector3 s,uint col){var a=p-new Vector3(s.x,0,s.z)*.5f;var x=Vector3.right*s.x;var y=Vector3.up*s.y;var z=Vector3.forward*s.z;Quad(a,a+y,a+x+y,a+x,col);Quad(a+x,a+x+y,a+x+y+z,a+x+z,col);Quad(a+z+x,a+z+x+y,a+z+y,a+z,col);Quad(a+z,a+z+y,a+y,a,col);Quad(a+y,a+y+z,a+y+z+x,a+y+x,col);}
        public Transform Bake(Transform parent,string name,Material mat,List<Mesh> owned){var obj=new GameObject(name);obj.transform.SetParent(parent,false);var mesh=new Mesh{name=name};mesh.SetVertices(vertices);mesh.SetColors(colors);var indices=new int[vertices.Count];for(int i=0;i<indices.Length;i++)indices[i]=i;mesh.SetTriangles(indices,0);mesh.RecalculateNormals();mesh.RecalculateBounds();owned.Add(mesh);obj.AddComponent<MeshFilter>().sharedMesh=mesh;obj.AddComponent<MeshRenderer>().sharedMaterial=mat;return obj.transform;}
    }
}
