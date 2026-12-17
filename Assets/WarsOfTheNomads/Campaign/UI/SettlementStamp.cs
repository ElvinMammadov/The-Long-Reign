using UnityEngine;
using UnityEngine.UIElements;

namespace WarsOfTheNomads
{
    // Inked isometric miniatures: texture-free and crisp at the atlas's touch scale.
    internal sealed class SettlementStamp : VisualElement
    {
        readonly MapPlace site;
        public SettlementStamp(MapPlace site){this.site=site;pickingMode=PickingMode.Ignore;AddToClassList("stamp");generateVisualContent+=Draw;}
        void Draw(MeshGenerationContext ctx){var p=ctx.painter2D;Color Ink=new Color32(76,61,43,255),sun=new Color32(243,218,173,255),earth=new Color32(198,153,105,255),shade=new Color32(144,101,74,255),ivory=new Color32(248,237,207,255),cloth=new Color32(131,66,46,255);
            void Shape(Color c,params float[] coords){p.BeginPath();p.MoveTo(new Vector2(coords[0],coords[1]));for(int i=2;i<coords.Length;i+=2)p.LineTo(new Vector2(coords[i],coords[i+1]));p.ClosePath();p.fillColor=c;p.Fill();p.strokeColor=Ink;p.lineWidth=.8f;p.Stroke();}
            void Block(float x,float y,float w,float d,float h){Shape(earth,x-w,y,x,y+d,x,y+d-h,x-w,y-h);Shape(shade,x,y+d,x+w,y,x+w,y-h,x,y+d-h);Shape(sun,x-w,y-h,x,y-h-d,x+w,y-h,x,y+d-h);}
            void Yurt(float x,float y,float k){Shape(sun,x-12*k,y-6*k,x+12*k,y-6*k,x+12*k,y,x+7*k,y+3*k,x-6*k,y+3*k,x-12*k,y);Shape(ivory,x-14*k,y-6*k,x-3*k,y-14*k,x+3*k,y-14*k,x+14*k,y-6*k,x+5*k,y-4*k,x-5*k,y-4*k);Shape(cloth,x-11*k,y-3*k,x+11*k,y-3*k,x+11*k,y-2*k,x-11*k,y-2*k);Shape(Ink,x-2*k,y+2*k,x-2*k,y-4*k,x+2*k,y-4*k,x+2*k,y+2*k);}
            if(site.IsCamp){Yurt(39,17,.67f);Yurt(20,27,1);return;}
            Block(29,24,22,7,5);Block(21,18,6,2,5);Block(33,15,6,2,4);Block(42,20,5,2,4);
            if(site.Stock>=30){Shape(new Color32(121,147,132,255),23,13,24,10,27,7,30,6,33,8,36,13,30,15);}
            foreach(int x in new[]{8,49})Block(x,23,3,1.5f,7);Block(24,29,3,1.6f,7);Block(33,29,3,1.6f,7);Shape(Ink,26,29,26,25,28,23,30,25,30,29);
        }
    }
}
