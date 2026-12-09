using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Unity.AI.Navigation;
namespace Paranormal.Editor {
 public static class DemoSceneBuilder {
  const string Path="Assets/Scenes/AbandonedHouse.unity";
  [MenuItem("Paranormal/Generate Playable House Demo")]
  public static void GenerateAndSave(){
   if(!AssetDatabase.IsValidFolder("Assets/Scenes"))AssetDatabase.CreateFolder("Assets","Scenes");
   var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
   Material wall=Mat(new Color(.29f,.28f,.26f)),floor=Mat(new Color(.13f,.14f,.14f)),wood=Mat(new Color(.23f,.13f,.08f)),ghostMat=Mat(new Color(.45f,.78f,.82f));
   Cube("Floor",new Vector3(0,-.15f,0),new Vector3(22,.3f,16),floor);
   Cube("North wall left",new Vector3(-5.8f,1.6f,7.88f),new Vector3(10.4f,3.2f,.24f),wall);
   Cube("North wall right",new Vector3(5.8f,1.6f,7.88f),new Vector3(10.4f,3.2f,.24f),wall);
   Cube("South wall",new Vector3(0,1.6f,-7.88f),new Vector3(22,3.2f,.24f),wall);
   Cube("West wall",new Vector3(-10.88f,1.6f,0),new Vector3(.24f,3.2f,16),wall);
   Cube("East wall",new Vector3(10.88f,1.6f,0),new Vector3(.24f,3.2f,16),wall);
   // Partition segments leave 1.5 m door openings.
   SegmentsX("Bedroom partition", -2.5f,-1.5f,wall); SegmentsX("Back room partition",4.5f,-1.5f,wall);
   SegmentsZ("Living partition",-3.2f,2f,wall); SegmentsZ("Utility partition",6.2f,2f,wall);
   Cube("Dining table",new Vector3(-6.5f,.65f,-3.5f),new Vector3(2.2f,.18f,1.3f),wood);
   Cube("Cabinet",new Vector3(-9.2f,1f,2.6f),new Vector3(.8f,2f,1.1f),wood);
   Cube("Sofa",new Vector3(7.5f,.55f,-4.7f),new Vector3(2.8f,1.1f,1.1f),wood);
   Cube("Bed",new Vector3(7.2f,.35f,4.8f),new Vector3(3.2f,.7f,2.1f),wood);
   var sun=new GameObject("Moonlight").AddComponent<Light>();sun.type=LightType.Directional;sun.intensity=.22f;sun.transform.rotation=Quaternion.Euler(45,-25,0);
   Lamp("Hall lamp",new Vector3(0,2.6f,0));Lamp("Bedroom lamp",new Vector3(7,2.5f,4));
   var player=new GameObject("Player");player.transform.position=new Vector3(0,.15f,-6.2f);
   var cc=player.AddComponent<CharacterController>();cc.height=1.8f;cc.radius=.32f;cc.center=new Vector3(0,.9f,0);
   var cam=new GameObject("Player Camera").AddComponent<Camera>();cam.tag="MainCamera";cam.transform.SetParent(player.transform);cam.transform.localPosition=new Vector3(0,1.58f,0);
   player.AddComponent<PlayerController>();player.AddComponent<Inventory>();var journal=player.AddComponent<GhostEvidenceJournal>();var inter=player.AddComponent<PlayerInteractor>();
   var so=new SerializedObject(inter);so.FindProperty("viewCamera").objectReferenceValue=cam;so.ApplyModifiedProperties();
   var flashlight=cam.gameObject.AddComponent<Light>();flashlight.type=LightType.Spot;flashlight.range=16;flashlight.intensity=2.1f;flashlight.spotAngle=58;
   Pickup("EMF reader",new Vector3(-8.2f,.8f,5.1f),wood);Pickup("UV flashlight",new Vector3(-6.8f,.8f,5.1f),wood);
   Pickup("Spirit notebook",new Vector3(-6.8f,.15f,-3.5f),wood);Pickup("House key",new Vector3(8.7f,.5f,-4.7f),wood);
   var ghost=GameObject.CreatePrimitive(PrimitiveType.Capsule);ghost.name="Wandering Presence";ghost.transform.position=new Vector3(8.5f,1f,2.5f);ghost.GetComponent<Renderer>().sharedMaterial=ghostMat;
   var agent=ghost.AddComponent<NavMeshAgent>();agent.radius=.35f;agent.height=1.9f;
   var ai=ghost.AddComponent<GhostAI>();
   var nav=new GameObject("Navigation Surface").AddComponent<NavMeshSurface>();nav.collectObjects=CollectObjects.All;nav.useGeometry=NavMeshCollectGeometry.PhysicsColliders;nav.BuildNavMesh();
   Transform[] pts=new Transform[4];Vector3[] pos={new Vector3(0,0,1),new Vector3(-7,0,1),new Vector3(7,0,-5),new Vector3(7,0,5)};
   for(int n=0;n<4;n++){var p=new GameObject("Patrol "+n);p.transform.position=pos[n];pts[n]=p.transform;}
   ai.Configure(player.transform,pts);
   BuildHud(player.GetComponent<PlayerController>(),inter,flashlight);
   EditorSceneManager.SaveScene(scene,Path);EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Path,true)};AssetDatabase.SaveAssets();
   Debug.Log("Generated playable mission: "+Path);
  }
  static void SegmentsX(string n,float x,float z,Material m){Cube(n+" left",new Vector3(x-3f,1.5f,z),new Vector3(5.2f,3f,.18f),m);Cube(n+" right",new Vector3(x+3f,1.5f,z),new Vector3(5.2f,3f,.18f),m);}
  static void SegmentsZ(string n,float x,float z,Material m){Cube(n+" left",new Vector3(x,1.5f,z-2.8f),new Vector3(.18f,3f,5.4f),m);Cube(n+" right",new Vector3(x,1.5f,z+2.8f),new Vector3(.18f,3f,5.4f),m);}
  static void Pickup(string n,Vector3 p,Material m){var o=Cube(n,p,new Vector3(.35f,.12f,.22f),m);o.AddComponent<Interactable>().Configure(n,true);}
  static GameObject Cube(string n,Vector3 p,Vector3 s,Material m){var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=n;o.transform.position=p;o.transform.localScale=s;o.GetComponent<Renderer>().sharedMaterial=m;return o;}
  static Material Mat(Color c){var m=new Material(Shader.Find("Standard"));m.color=c;return m;}
  static void Lamp(string n,Vector3 p){var o=new GameObject(n);o.transform.position=p;var l=o.AddComponent<Light>();l.type=LightType.Point;l.range=5;l.intensity=1.1f;l.color=new Color(1f,.8f,.58f);}
  static void BuildHud(PlayerController p,PlayerInteractor i,Light f){
   var es=new GameObject("EventSystem");es.AddComponent<EventSystem>();es.AddComponent<StandaloneInputModule>();
   var go=new GameObject("Mobile HUD",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));var c=go.GetComponent<Canvas>();c.renderMode=RenderMode.ScreenSpaceOverlay;
   var scaler=go.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);NotebookUI.Create(c.transform,p.GetComponent<GhostEvidenceJournal>());
   var look=new GameObject("Look Area",typeof(RectTransform),typeof(Image),typeof(MobileLookArea));look.transform.SetParent(c.transform,false);
   var rt=look.GetComponent<RectTransform>();rt.anchorMin=new Vector2(.4f,.05f);rt.anchorMax=new Vector2(.97f,.95f);rt.offsetMin=rt.offsetMax=Vector2.zero;
   var im=look.GetComponent<Image>();im.color=new Color(1,1,1,.01f);look.GetComponent<MobileLookArea>().Setup(p);look.transform.SetAsFirstSibling();
   MoveButton(c.transform,"↑",new Vector2(170,245),Vector2.up,p);MoveButton(c.transform,"↓",new Vector2(170,65),Vector2.down,p);MoveButton(c.transform,"←",new Vector2(65,155),Vector2.left,p);MoveButton(c.transform,"→",new Vector2(275,155),Vector2.right,p);
   Button(c.transform,"ВЗЯТЬ",new Vector2(-160,120),()=>i.Interact());Button(c.transform,"ФОНАРЬ",new Vector2(-160,250),()=>f.enabled=!f.enabled);
  }
  static void MoveButton(Transform parent,string label,Vector2 pos,Vector2 axis,PlayerController p){
   var b=Button(parent,label,pos,null);b.gameObject.AddComponent<MobileMoveButton>().Setup(p,axis);
  }
  static Button Button(Transform parent,string label,Vector2 pos,UnityEngine.Events.UnityAction action){
   var o=new GameObject(label,typeof(RectTransform),typeof(Image),typeof(Button));o.transform.SetParent(parent,false);var r=o.GetComponent<RectTransform>();
   bool right=pos.x<0;r.anchorMin=r.anchorMax=right?new Vector2(1,0):Vector2.zero;r.anchoredPosition=pos;r.sizeDelta=new Vector2(150,100);
   o.GetComponent<Image>().color=new Color(.1f,.16f,.18f,.76f);var b=o.GetComponent<Button>();if(action!=null)b.onClick.AddListener(action);
   var t=new GameObject("Label",typeof(RectTransform),typeof(Text));t.transform.SetParent(o.transform,false);var tr=t.GetComponent<RectTransform>();tr.anchorMin=Vector2.zero;tr.anchorMax=Vector2.one;tr.offsetMin=tr.offsetMax=Vector2.zero;
   var text=t.GetComponent<Text>();text.text=label;text.alignment=TextAnchor.MiddleCenter;text.font=Resources.GetBuiltinResource<Font>("Arial.ttf");text.fontSize=26;text.color=Color.white;return b;
  }
 }
}