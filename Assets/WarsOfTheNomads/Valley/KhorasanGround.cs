using UnityEngine;

namespace WarsOfTheNomads
{
    // An imagined Nasa frontier oasis: level occupied ground, a stream cut,
    // alluvial fans and broken ridgelines. Not a survey of a particular valley.
    internal static class KhorasanGround
    {
        public static float Stream(float z) => 7.5f + Mathf.Sin(z*.13f)*1.6f;
        public static float Height(float x,float z) {
            float east=x-Stream(z), n=Mathf.PerlinNoise(x*.135f+20,z*.145f+40);
            float shelf=Mathf.SmoothStep(0,1,Mathf.Clamp01((east-2)/6));
            float west=Mathf.SmoothStep(0,1,Mathf.Clamp01((-x-10)/7));
            float ridge=Mathf.Clamp01((z-9)/9);
            float folds=.5f+.5f*Mathf.Cos(x*.29f+z*.39f+n*2.4f);
            return (shelf*2.5f+west*1.4f)*(.28f+n*.8f+folds*.32f)+ridge*(2.3f+n*5.3f+folds*3.3f)*Mathf.Clamp01((Mathf.Abs(east)-2)/7);
        }
        static Vector3 Vertex(int x,int z)=>new Vector3(x,Height(x,z)-.025f,z);
        static Color32 Tint(Vector3 p){float bed=Mathf.Abs(p.x-Stream(p.z));float noise=Mathf.PerlinNoise(30+p.x*.15f,40+p.z*.17f);var dry=Color.Lerp(new Color32(182,151,109,255),new Color32(212,185,136,255),noise);var col=Color.Lerp(new Color32(147,157,104,255),dry,Mathf.SmoothStep(0,1,(bed+noise*3-2)/8));return Color.Lerp(col,new Color32(149,127,116,255),Mathf.Clamp01((p.y-2)*.19f));}
        public static void Draw(ValleyMesh m){
            m.GroundGrid(-44,44,-32,50,2,Vertex,Tint);
            // Pale exposed gravel, then blue-green water: one continuous winding channel.
            for(int z=-32;z<50;z++){float a=Stream(z),b=Stream(z+1);foreach(float w in new[]{1.85f,1.30f}){float y=w>1.5f?0:.018f;m.Quad(new Vector3(a-w,y,z),new Vector3(b-w,y,z+1),new Vector3(b+w,y,z+1),new Vector3(a+w,y,z),w>1.5f?0xcbbb94u:0x639b99u);} }
            var r=new System.Random(1035);float Range(float lo,float hi)=>lo+(hi-lo)*(float)r.NextDouble();
            for(int i=0;i<360;i++){float x=Range(-29,30),z=Range(-21,27),bed=Mathf.Abs(x-Stream(z));if(bed<1.9f)continue;var p=new Vector3(x,Height(x,z),z);if(bed>10 && i%3==0){float w=Range(.18f,.65f);m.Solid(p,new Vector3(w,.36f*w,w*.65f),0xa58b71);}else{uint color=bed<4?0x747f49u:0xa1935au; m.Triangle(p-Vector3.right*.10f,p+new Vector3(-.12f,.24f,0),p,color);m.Triangle(p,p+new Vector3(.14f,.19f,.04f),p+Vector3.right*.12f,color);} }
            // Distant peaks sit behind the eroded foreground ridge, not in the pasture.
            for(int i=0;i<17;i++){float x=-52+i*6.5f,z=Range(30,41);m.Ring(new Vector3(x,1,z),Range(7,13),Range(4,9),.06f,Range(8,14),i%2==0?0xafa095u:0xa1948du,7,Range(-2,2));}
        }
    }
}
