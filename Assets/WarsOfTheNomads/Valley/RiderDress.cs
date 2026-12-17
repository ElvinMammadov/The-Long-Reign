using UnityEngine;

namespace WarsOfTheNomads
{
    // Stylized costume and carried equipment; all geometry is original, in model space.
    internal static class RiderDress
    {
        static readonly uint[] cloth={0x384f67,0xad7050,0x646f54,0x734a3f,0x536879};
        public static void Draw(ValleyMesh m,int i){uint wool=cloth[i];bool archer=i<3;uint leather=0x624332,metal=0xb4aaa0;
            m.Ring(new Vector3(0,1.14f,-.03f),.265f,.25f,.75f,.37f,wool);
            m.Solid(new Vector3(0,1.42f,-.04f),new Vector3(.44f,.35f,.33f),wool);
            m.Ring(new Vector3(0,1.42f,-.03f),.235f,.20f,.98f,.075f,leather);
            m.Stroke(new Vector3(-.14f,1.68f,-.14f),new Vector3(.09f,1.46f,-.20f),.024f,0xc9ad78);
            m.Solid(new Vector3(0,1.72f,-.015f),new Vector3(.245f,.27f,.255f),i%2==0?0xb78563u:0xc49770u);
            m.Ring(new Vector3(0,1.67f,-.08f),.14f,.13f,.83f,.12f,0xc9b89a);
            if(i==0 || i==3){m.Ring(new Vector3(0,1.91f,0),.162f,.16f,.72f,.11f,0xd4bd96);m.Ring(new Vector3(0,1.93f,0),.165f,.166f,1,.035f,0xa28b70);}
            else m.Ring(new Vector3(0,1.92f,0),.155f,.16f,.30f,.16f,archer?0x674e3cu:0x747676u);
            foreach(float x in new[]{-.28f,.28f}){m.Box(new Vector3(x,.81f,-.03f),new Vector3(.13f,.46f,.18f),0x584438);m.Box(new Vector3(x,.80f,.04f),new Vector3(.15f,.10f,.25f),0x514034);m.Stroke(new Vector3(x*.65f,1.66f,-.04f),new Vector3(x,1.42f,.23f),.077f,wool);}
            if(archer){ // Curved bow beside the rider; the quiver reads separately from the bow at game zoom.
                Vector3[] arc={new Vector3(-.43f,1.00f,.30f),new Vector3(-.43f,1.17f,.44f),new Vector3(-.43f,1.44f,.52f),new Vector3(-.43f,1.72f,.45f),new Vector3(-.43f,1.90f,.29f)};
                for(int j=1;j<arc.Length;j++)m.Stroke(arc[j-1],arc[j],.032f,0x694128);m.Stroke(arc[0],arc[4],.012f,0xdcc7a2);
                var q=new Vector3(.30f,1.04f,-.38f);var mouth=q+new Vector3(.08f,.59f,-.12f);m.Stroke(q,mouth,.105f,leather);
                for(int j=0;j<3;j++){var tip=mouth+new Vector3((j-1)*.064f,.25f+j*.035f,-.065f);m.Stroke(mouth,tip,.014f,0xb89a75);m.Stroke(tip,tip+new Vector3(.01f,.10f,-.018f),.031f,0xe5d1af);}
            }
            var grip=new Vector3(.36f,1.42f,.14f);var end=grip+new Vector3(.09f,-.36f,-.61f);m.Stroke(grip,end,archer?.044f:.065f,archer?leather:0x554438);m.Stroke(end,end+new Vector3(0,-.02f,-.045f),.053f,metal);
            m.Stroke(grip+new Vector3(-.11f,0,0),grip+new Vector3(.11f,0,0),.029f,metal);m.Stroke(grip,grip+new Vector3(-.02f,.11f,.19f),.037f,0xaa8658);
            if(!archer){ // One exposed steel silhouette, carried upright in the camp portrait.
                var h=new Vector3(-.32f,1.52f,.27f);var edge=h+new Vector3(-.12f,.66f,.09f);var tip=edge+new Vector3(-.05f,.14f,.03f);
                m.Stroke(h-Vector3.up*.14f,h,.034f,leather);m.Stroke(h-Vector3.right*.12f,h+Vector3.right*.12f,.027f,metal);
                m.Quad(h-Vector3.right*.039f,edge-Vector3.right*.028f,edge+Vector3.forward*.028f,h+Vector3.forward*.028f,0xa7b0b0);m.Quad(h+Vector3.forward*.028f,edge+Vector3.forward*.028f,edge+Vector3.right*.038f,h+Vector3.right*.045f,0xe7e1cb);m.Triangle(edge-Vector3.right*.028f,tip,edge+Vector3.right*.038f,metal);
            }
        }
    }
}
