using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace WarsOfTheNomads
{
    // Original, schematic courtyard town. Seed and market size vary by settlement.
    internal sealed class CityVisit
    {
        readonly GameObject world=new GameObject("City close-up");readonly List<Mesh> meshes=new List<Mesh>();readonly Material mat;readonly Camera cam;readonly VisualElement overlay;float zoom=9.1f,angle=-25,pitch=41;Vector3 focus=Vector3.up;
        public CityVisit(VisualElement parent,MapPlace town,Action back){mat=new Material(Resources.Load<Shader>("ValleyPaint"));var m=new ValleyMesh();new TownQuarter(m,town);
            m.Bake(world.transform,town.Name+" · gate and market",mat,meshes);var view=new GameObject("City camera");view.transform.SetParent(world.transform,false);cam=view.AddComponent<Camera>();cam.depth=20;cam.orthographic=true;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color32(206,190,158,255);Pose();
            overlay=new VisualElement();overlay.AddToClassList("valley");overlay.styleSheets.Add(Resources.Load<StyleSheet>("Valley"));parent.Add(overlay);var bar=new VisualElement();bar.AddToClassList("valley-bar");overlay.Add(bar);var name=new Label(town.Name+" · city quarter");name.AddToClassList("valley-title");bar.Add(name);bar.Add(new Button(()=>{angle+=45;Pose();}){text="Rotate"});bar.Add(new Button(()=>{zoom=Mathf.Min(15,zoom+2);Pose();}){text="−"});bar.Add(new Button(()=>{zoom=Mathf.Max(4,zoom-2);Pose();}){text="+"});bar.Add(new Button(back){text="Regional map"});var space=new VisualElement();space.style.flexGrow=1;overlay.Add(space);var landmarks=new VisualElement();landmarks.AddToClassList("valley-bar");overlay.Add(landmarks);
            void View(string label,Vector3 target,float size,float bearing,float tilt){landmarks.Add(new Button(()=>{focus=target;zoom=size;angle=bearing;pitch=tilt;Pose();}){text=label});}
            View("Overview",Vector3.up,9.1f,-25,41);
            View("Market lane",new Vector3(-.2f,1,0),4.2f,-14,31);
            if(town.Name=="Nishapur")View("Potters’ yard",new Vector3(-1.5f,1,4),3.4f,-25,37);
            View("Bathhouse",new Vector3(4.8f,1.6f,3.1f),3.8f,22,32);
            var note=new Label(town.Trade+" · illustrative reconstruction");note.AddToClassList("valley-note");overlay.Add(note);}
        void Pose(){cam.transform.rotation=Quaternion.Euler(pitch,angle,0);cam.transform.position=focus-cam.transform.forward*32;cam.orthographicSize=zoom;}
        public void Dispose(){overlay.RemoveFromHierarchy();foreach(var m in meshes)UnityEngine.Object.Destroy(m);UnityEngine.Object.Destroy(mat);if(world!=null){world.SetActive(false);UnityEngine.Object.Destroy(world);}}
    }
}
