using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace WarsOfTheNomads
{
    internal sealed class CampValley
    {
        readonly GameObject world; readonly ValleyArt art; readonly Camera cam; readonly VisualElement overlay, surface; readonly Label note;
        Vector3 focus=new Vector3(-1,0,1), destination; float zoom=8.6f,cycle; bool selected, moving, dragged, multi;
        int pointer=-1; Vector2 start, previous; readonly Func<string> household;
        public CampValley(VisualElement frame,Func<string> household,Action back,string returnLabel="Campaign map"){this.household=household;world=new GameObject("Khorasan valley");art=new ValleyArt(world.transform);
            var view=new GameObject("Valley camera");view.transform.SetParent(world.transform,false);cam=view.AddComponent<Camera>();cam.depth=20;cam.orthographic=true;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color32(196,210,195,255);cam.nearClipPlane=.1f;cam.farClipPlane=110;CameraPose();
            overlay=new VisualElement();overlay.AddToClassList("valley");overlay.styleSheets.Add(Resources.Load<StyleSheet>("Valley"));frame.Add(overlay);
            var bar=new VisualElement();bar.AddToClassList("valley-bar");overlay.Add(bar);var title=new Label("Khorasan · Nasa frontier");title.AddToClassList("valley-title");bar.Add(title);
            Btn(bar,"Inspect riders",()=>{focus=art.Group.position;zoom=2.6f;CameraPose();SelectRiders();});
            Btn(bar,"−",()=>Zoom(1.2f));Btn(bar,"+",()=>Zoom(-1.2f));Btn(bar,returnLabel,back);
            surface=new VisualElement();surface.AddToClassList("valley-ground");overlay.Add(surface);note=new Label("Tap a yurt or the riders. Drag to pan · pinch to zoom.");note.AddToClassList("valley-note");overlay.Add(note);
            surface.RegisterCallback<PointerDownEvent>(e=>{if(pointer!=-1){multi=true;dragged=true;return;}pointer=e.pointerId;start=previous=e.position;dragged=false;multi=false;surface.CapturePointer(pointer);});
            surface.RegisterCallback<PointerMoveEvent>(e=>{if(e.pointerId!=pointer||multi)return;Vector2 pos=e.position;if(!dragged&&(pos-start).magnitude<7)return;dragged=true;Pan(previous,pos);previous=pos;});
            surface.RegisterCallback<PointerUpEvent>(e=>{if(e.pointerId!=pointer)return;if(!dragged&&!multi)Tap(e.position);surface.ReleasePointer(pointer);pointer=-1;});
            surface.RegisterCallback<PointerCaptureOutEvent>(e=>{if(pointer==e.pointerId)pointer=-1;});
            surface.RegisterCallback<PointerCancelEvent>(e=>{if(pointer==e.pointerId){dragged=true;pointer=-1;}});
            surface.RegisterCallback<WheelEvent>(e=>Zoom(e.delta.y*.15f));
        }
        static void Btn(VisualElement parent,string name,Action action){parent.Add(new Button(action){text=name});}
        void CameraPose(){cam.orthographicSize=zoom;cam.transform.rotation=Quaternion.Euler(42,12,0);cam.transform.position=focus-cam.transform.forward*32;}
        void Zoom(float delta){zoom=Mathf.Clamp(zoom+delta,2.4f,13);CameraPose();}
        bool Ground(Vector2 panelPos,out Vector3 point){var full=overlay.panel.visualTree.worldBound;var ray=cam.ViewportPointToRay(new Vector3((panelPos.x-full.xMin)/full.width,1-(panelPos.y-full.yMin)/full.height,0));float low=0,high=100;for(int i=0;i<17;i++){float t=(low+high)*.5f;var p=ray.GetPoint(t);if(p.y>KhorasanGround.Height(p.x,p.z))low=t;else high=t;}point=ray.GetPoint(high);return high<99.99f;}
        void Pan(Vector2 from,Vector2 to){if(Ground(from,out var a)&&Ground(to,out var b)){focus+=a-b;focus.x=Mathf.Clamp(focus.x,-10,11);focus.z=Mathf.Clamp(focus.z,-8,9);CameraPose();}}
        public void Tap(Vector2 pos){if(!Ground(pos,out var hit))return;
            // Check the near silhouettes as well as their ground footprints in the angled view.
            var picked=hit;var offset=cam.transform.forward;offset.y=0;
            foreach(var home in ValleyArt.Homes)if(Vector3.Distance(hit-offset*.85f,home)<1.95f){selected=false;art.Selection.gameObject.SetActive(false);note.text="Household yurt   ·   "+household();return;}
            var local=art.Group.InverseTransformPoint(hit-offset*.8f);
            if((Mathf.Abs(local.x)<1.85f && Mathf.Abs(local.z)<2.45f)||Vector3.Distance(hit,ValleyArt.Tether)<2){SelectRiders();return;}
            if(!selected){note.text="Select the riders or their tether first. Drag to explore.";return;}
            destination=new Vector3(Mathf.Clamp(picked.x,-17,17),0,Mathf.Clamp(picked.z,-12,13));destination.y=KhorasanGround.Height(destination.x,destination.z);art.Marker.position=destination+Vector3.up*.07f;art.Marker.gameObject.SetActive(true);moving=true;note.text="Riders moving   ·   Tap another spot to change the order.";
        }
        void SelectRiders(){selected=true;art.Selection.gameObject.SetActive(true);note.text="Five riders selected · 3 mounted archers, 2 sword-bearing retainers. Tap open ground to move.";}
        public void Tick(float dt){if(Input.touchCount==2 && pointer!=-1){multi=dragged=true;var a=Input.GetTouch(0);var b=Input.GetTouch(1);float now=(a.position-b.position).magnitude,old=(a.position-a.deltaPosition-b.position+b.deltaPosition).magnitude;if(now>10 && old>10)Zoom(zoom*(old/now-1));}
            if(!moving)return;var d=destination-art.Group.position;d.y=0;if(d.magnitude<.06f){moving=false;art.Marker.gameObject.SetActive(false);art.Animate(0,false);if(selected)note.text="Riders arrived. Tap ground for another order.";return;}
            art.Group.rotation=Quaternion.RotateTowards(art.Group.rotation,Quaternion.LookRotation(d),180*dt);
            if(Vector3.Dot(art.Group.forward,d.normalized)>.70f){var pos=art.Group.position+Vector3.ClampMagnitude(d,2.8f*dt);pos.y=KhorasanGround.Height(pos.x,pos.z);art.Group.position=pos;}art.GroundRiders();
            cycle+=dt*9;art.Animate(cycle,true);
        }
        public void Dispose(){overlay.RemoveFromHierarchy();art.Dispose();if(world!=null){world.SetActive(false);UnityEngine.Object.Destroy(world);}}
    }
}
