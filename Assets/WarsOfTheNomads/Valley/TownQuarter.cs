using UnityEngine;

namespace WarsOfTheNomads
{
    // Original art kit: an illustrative neighbourhood, not a plan of any excavated city.
    internal sealed class TownQuarter
    {
        const uint Brick=0xc49368, Chalk=0xecd0a3, Wood=0x78583d, Dark=0x654e40, Sage=0x69794e, Blue=0x477977;
        readonly ValleyMesh m; readonly System.Random rng;
        float R(float lo,float hi)=>Mathf.Lerp(lo,hi,(float)rng.NextDouble());
        void Box(float x,float y,float z,float w,float h,float d,uint c)=>m.Box(new Vector3(x,y,z),new Vector3(w,h,d),c);
        void Disc(float x,float y,float z,float w,float d,uint c)=>m.Ring(new Vector3(x,y,z),w,d,1,.012f,c,16);
        void Shadow(float x,float z,float w,float d)=>Disc(x+.26f,.025f,z+.16f,w,d,0xb99972);
        void Tree(float x,float z,float h){Shadow(x,z,.75f,.48f);m.Ring(new Vector3(x,0,z),.15f,.13f,.65f,h*.65f,Wood,7);m.Solid(new Vector3(x,h*.4f,z),new Vector3(1.15f,h*.7f,1.03f),Sage);m.Solid(new Vector3(x-.22f,h*.65f,z-.14f),new Vector3(.86f,h*.43f,.80f),0x889454);}
        void Jar(float x,float y,float z,float r,uint c){m.Ring(new Vector3(x,y,z),r*.58f,r*.58f,1.72f,r,c,9);m.Ring(new Vector3(x,y+r,z),r,r,.5f,r*.7f,c,9);m.Ring(new Vector3(x,y+r*1.7f,z),r*.56f,r*.56f,1,.06f,Chalk,9);}
        void Dome(float x,float y,float z,float r,uint c){for(int i=0;i<6;i++){float a=i*Mathf.PI/12,b=(i+1)*Mathf.PI/12;float radius=r*Mathf.Cos(a);m.Ring(new Vector3(x,y+r*Mathf.Sin(a)*.84f,z),radius,radius,Mathf.Max(.01f,Mathf.Cos(b)/Mathf.Cos(a)),r*(Mathf.Sin(b)-Mathf.Sin(a))*.84f,c,16);}}
        // A real opening under a brick arch. Alternate wedge colours keep the ring legible at phone scale.
        void Arch(float x,float z,float baseY,float r,float thick,float depth){for(int i=0;i<12;i++){float a=i*Mathf.PI/12,b=(i+1)*Mathf.PI/12;Vector3 P(float t,float rad,float dz)=>new Vector3(x+rad*Mathf.Cos(t),baseY+rad*Mathf.Sin(t),z+dz);uint c=i%2==0?Chalk:0xd6b68c;m.Quad(P(a,r,0),P(b,r,0),P(b,r+thick,0),P(a,r+thick,0),c);m.Quad(P(a,r,0),P(a,r,depth),P(b,r,depth),P(b,r,0),Wood);m.Quad(P(a,r+thick,0),P(b,r+thick,0),P(b,r+thick,depth),P(a,r+thick,depth),Brick);}}
        void House(float x,float z,float w,float d,float h){uint c=rng.Next(2)==0?0xd5ad83u:0xc79971u;Shadow(x,z,w*.75f,d*.72f);Box(x,0,z,w,h,d,c);Box(x,h,z,w+.13f,.11f,d+.14f,Chalk);Box(x,h+.11f,z+d*.45f,w,.2f,.12f,c);Box(x-w*.46f,h+.11f,z,.13f,.2f,d,c);Box(x-.28f,.02f,z-d*.5f-.018f,.40f,.85f,.045f,Dark);Box(x-.28f,.84f,z-d*.5f-.035f,.57f,.12f,.10f,Wood);for(int i=0;i<2;i++){Box(x+w*.25f,.60f+i*.25f,z-d*.5f-.024f,.26f,.13f,.05f,Dark);Box(x+w*.5f+.012f,.80f,z+(i-.5f)*.57f,.045f,.34f,.22f,Dark);}for(int i=0;i<3;i++)Box(x+(i-1)*w*.29f,h-.12f,z-d*.5f,.10f,.09f,.29f,Wood);if(rng.Next(3)==0)Jar(x,h+.12f,z,.19f,0xb2744c);}
        void Stall(float x,float z,uint cloth){Shadow(x,z,.86f,.69f);for(int i=0;i<4;i++)Box(x+(i%2-.5f)*1.32f,0,z+(i/2-.5f)*1.02f,.07f,i<2?1.08f:1.38f,.07f,Wood);for(int j=0;j<5;j++){float l=x-.80f+j*.32f;uint c=j==1||j==3?Chalk:cloth;m.Quad(new Vector3(l,1.12f,z-.64f),new Vector3(l,1.41f,z+.6f),new Vector3(l+.32f,1.41f,z+.6f),new Vector3(l+.32f,1.12f,z-.64f),c);Box(l+.16f,.97f,z-.63f,.32f,.15f,.035f,c);}Box(x,.2f,z,1.2f,.22f,.76f,Wood);for(int j=0;j<3;j++)Jar(x+(j-1)*.35f,.42f,z,.14f,0xa56343);}
        void Wall(float x,float z,float length,bool side){Box(x,0,z,side?.45f:length,1.35f,side?length:.45f,Brick);Box(x,1.35f,z,side?.52f:length,.10f,side?length:.52f,Chalk);int count=Mathf.FloorToInt(length/.65f);for(int i=0;i<count;i++){float t=(i-(count-1)*.5f)*.65f;Box(x+(side?0:t),1.44f,z+(side?t:0),.27f,.25f,.26f,Brick);}}
        void Tower(float x,float z,float h){Shadow(x,z,.95f,.78f);m.Ring(new Vector3(x,0,z),.83f,.83f,.84f,h,Brick,12);m.Ring(new Vector3(x,h,z),.76f,.76f,1,.16f,Chalk,12);for(int j=0;j<8;j++){float a=j*Mathf.PI/4;Box(x+.62f*Mathf.Cos(a),h+.16f,z+.62f*Mathf.Sin(a),.23f,.29f,.23f,Brick);}Box(x,h*.55f,z-.75f,.10f,.42f,.05f,Dark);}
        public TownQuarter(ValleyMesh mesh,MapPlace town){m=mesh;rng=new System.Random(town.Stock); // dry terraces and irrigated orchard beyond the walls
            for(int x=-32;x<32;x+=2)for(int z=-28;z<34;z+=2){Vector3 P(int a,int b)=>new Vector3(a,-.12f+Mathf.Max(0,Mathf.Abs(a)-12)*.12f*Mathf.PerlinNoise(9+a*.17f,b*.15f+20),b);Color32 Tint(Vector3 p)=>Color.Lerp(new Color32(162,148,100,255),new Color32(210,179,130,255),Mathf.PerlinNoise(p.x*.14f+14,p.z*.17f+8));var a=P(x,z);var b=P(x,z+2);var c=P(x+2,z+2);var d=P(x+2,z);m.GroundFacet(a,b,c,Tint(a),Tint(b),Tint(c));m.GroundFacet(a,c,d,Tint(a),Tint(c),Tint(d));}
            Box(0,-.16f,0,18,.18f,13,0xd7ba91);Box(0,-.09f,-10,2,.10f,9,0xd9bd93);for(int i=0;i<6;i++){Box(-8+i*.5f,-.06f,-9,.32f,.09f,4,0x939858);Tree(10.8f,-5+i*2.2f,R(1.7f,2.7f));}Box(9.7f,-.07f,-1,.44f,.08f,23,0x61968a);
            Wall(-9,0,13,true);Wall(9,0,13,true);Wall(0,6.5f,18,false);Wall(-5.1f,-6.5f,7.8f,false);Wall(5.1f,-6.5f,7.8f,false);foreach(int sign in new[]{-1,1}){Tower(sign*9,6.5f,2.4f);Tower(sign*9,-6.5f,2.1f);Tower(sign*1.48f,-6.52f,2.8f);}Arch(0,-6.83f,1.3f,1.02f,.35f,.75f);
            // Irregular residential blocks flank a continuous gate-to-market lane.
            for(int j=0;j<3;j++)for(int i=0;i<2;i++){float x=-7+i*2.65f+R(-.25f,.25f),z=-4.5f+j*3.12f+R(-.3f,.3f);House(x,z,R(1.7f,2.3f),R(1.6f,2.25f),R(1.1f,2.05f));if(j!=1)House(x+.65f,z+.81f,1.12f,1.05f,R(.82f,1.5f));}for(int j=0;j<2;j++){House(6.6f,-3.9f+j*3.1f,2.7f,2.1f,R(1.3f,2.15f));House(3.8f,-4.6f+j*2.8f,1.7f,1.7f,1.25f);}Tree(-3.05f,-.6f,2.2f);Tree(2.25f,-3.5f,2.05f);
            for(int j=0;j<4;j++)Stall(j%2==0?-1.7f:1.45f,-3.7f+j*1.74f,j%2==0?Blue:0xaf5a3d);
            // Domed bathhouse and its smaller service chambers define the roofline.
            House(4.8f,3.3f,4.7f,3.5f,1.9f);Dome(4.6f,2.01f,3.2f,1.49f,0xcbb08c);Dome(6.36f,2.01f,3.4f,.61f,Chalk);Arch(4.1f,1.47f,.97f,.48f,.16f,.18f);
            if(town.Name=="Nishapur"){for(int i=0;i<2;i++){float x=-2.2f+i*1.55f;m.Ring(new Vector3(x,0,4.45f),.64f,.64f,.66f,1.12f,0xb07351);Dome(x,1.12f,4.45f,.43f,0xa36648);Box(x,.02f,3.85f,.35f,.45f,.08f,Dark);}for(int i=0;i<9;i++)Jar(-2.8f+(i%5)*.45f,.03f,3.15f+i/5*.52f,.16f,0xb97e54);}
            for(int i=0;i<9;i++){float z=R(-5,4),x=R(-.64f,.73f);uint robe=i%2==0?Blue:0x96533b;m.Ring(new Vector3(x,.04f,z),.13f,.13f,.60f,.42f,robe,7);m.Solid(new Vector3(x,.44f,z),new Vector3(.17f,.18f,.17f),0xcd9977);}
        }
    }
}
