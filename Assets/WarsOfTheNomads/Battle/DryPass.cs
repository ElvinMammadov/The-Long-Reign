using UnityEngine;

namespace WarsOfTheNomads
{
    // Fictional upland practice ground. All playable positions (including outer
    // horses in a formation) lie on the flat floor; only the margins rise.
    internal static class DryPass
    {
        static float Height(float x,float z){
            float edge=Mathf.Max(Mathf.Abs(x)-10,Mathf.Abs(z)-6.7f);
            float rise=Mathf.SmoothStep(0,1,Mathf.Clamp01(edge/7));
            return rise*(1+4*Mathf.PerlinNoise(x*.17f+9,z*.12f+3)+1.4f*Mathf.Sin(.35f*x+.2f*z));
        }
        static Vector3 Point(int x,int z)=>new Vector3(x,Height(x,z),z);
        static Color32 Tint(Vector3 p){
            float noise=Mathf.PerlinNoise(p.x*.17f+6,p.z*.21f+40);
            var earth=Color.Lerp(new Color32(184,143,98,255),new Color32(215,185,139,255),noise);
            float wash=Mathf.Abs(p.z-(.24f*p.x+1+Mathf.Sin(.31f*p.x)));
            earth=Color.Lerp(new Color32(230,210,169,255),earth,Mathf.SmoothStep(0,1,Mathf.Clamp01(wash/1.7f)));
            return Color.Lerp(earth,new Color32(150,110,88,255),Mathf.Clamp01(p.y*.33f));
        }
        public static void Draw(ValleyMesh mesh){
            mesh.GroundGrid(-32,32,-24,30,1,Point,Tint);
            var rng=new System.Random(57);float Random(float lo,float hi)=>Mathf.Lerp(lo,hi,(float)rng.NextDouble());
            for(int i=0;i<160;i++){
                float x=Random(-19,19),z=Random(-13,17);bool rim=Mathf.Abs(x)>10 || Mathf.Abs(z)>6.8f;
                float width=rim?Random(.45f,1.55f):Random(.06f,.16f);var p=new Vector3(x,Height(x,z),z);
                mesh.Ring(p,width,width*.58f,.65f,width*.43f,i%2==0?0xa67d60u:0xb89b7au,6,.12f*width);
            }
        }
    }
}
