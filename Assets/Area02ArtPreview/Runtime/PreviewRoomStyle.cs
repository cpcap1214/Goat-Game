using System.Linq;using UnityEngine;using UnityEngine.InputSystem;using OneMoreTime;namespace Area02ArtPreview{
[DefaultExecutionOrder(900)]public sealed class PreviewRoomStyle:MonoBehaviour{
 public GameObject Overlay{get;private set;}public bool ShowingNew=>PreviewSession.NewArt;public int HiddenCount=>hidden.Length;
 Renderer[] hidden=new Renderer[0];bool[] originals;Color background;MainRoom room;PreviewLibrary library;RoomStyle style;
 public void Apply(RoomStyle data,PreviewLibrary source){room=GetComponent<MainRoom>();library=source;style=data;background=room.view.backgroundColor;var old=data.hiddenRoots.Select(p=>transform.Find(p)).Where(t=>t!=null).SelectMany(t=>t.GetComponentsInChildren<Renderer>(true)).Distinct().Where(r=>!KeepScenery(r)).ToArray();hidden=old;originals=old.Select(r=>r.enabled).ToArray();Overlay=Instantiate(data.overlay,transform);Overlay.name="Area02 visual overlay (no collision)";foreach(var bg in Overlay.GetComponentsInChildren<PreviewBackdrop>(true))bg.view=room.view;FinishBanks();SetArt(PreviewSession.NewArt);}
 // The replacement river ends at the crest. Keep the original animated
 // curtain and spray in front of the exit, including their authored opacity.
 static bool KeepScenery(Renderer r){
  return r.name=="Cavern depth"||r.name=="Recessed cave mouth"||r.name=="Continuous cave floor rim"||
   (r.name.StartsWith("Grand Waterfall — ")&&r.GetComponent<WaterFeature>());
 }
 void FinishBanks(){
  var root=Overlay.transform;
  if(style.sceneName=="Main_Room06"){
   // Both banks are 5 x 11. The old builder mistook the island for its switch.
   var island=transform.Find("Route and mechanisms/Plate grass island");
   var bank=root.Cast<Transform>().FirstOrDefault(t=>t.name.EndsWith("West forest bank / visual skin"));
   if(!island||!bank)return;
   var soil=island.Find("Rectangular grass column art");
   if(!soil)return;
   var west=transform.Find("Route and mechanisms/West forest bank");
   if(!west||!west.TryGetComponent<Collider2D>(out var from)||!island.TryGetComponent<Collider2D>(out var to))return;
   var copy=Instantiate(bank,root,false);
   copy.name="Plate island sandstone";
   // The island collider is only a thin deck. Align their top edges.
   copy.position+=new Vector3(to.bounds.center.x-from.bounds.center.x,to.bounds.max.y-from.bounds.max.y,0);
   var extra=soil.GetComponentsInChildren<Renderer>(true);
   hidden=hidden.Concat(extra).ToArray();
   originals=originals.Concat(extra.Select(r=>r.enabled)).ToArray();
  }else if(style.sceneName=="Main_Room08"){
   var palette=SceneryPalette.Load();
   var threshold=transform.Find("Route and mechanisms/08 Cavern threshold");
   if(!palette||!threshold||!threshold.TryGetComponent<Collider2D>(out var ground))return;
   var floor=ground.bounds;
   // This generated short fall and its backing would put a second crest
   // halfway down the tall curtain. Leave the receiving river untouched.
   var curtain=transform.GetComponentsInChildren<WaterFeature>()
    .FirstOrDefault(w=>w.name=="Grand Waterfall — shaded depth");
   if(curtain&&curtain.TryGetComponent<SpriteRenderer>(out var fall)&&fall.enabled){
    foreach(var cascade in root.GetComponentsInChildren<CascadeConnectionVisual>()){
     if(!cascade.extension)continue;
     var at=cascade.extension.bounds.center;
     if(at.x<fall.bounds.min.x||at.x>fall.bounds.max.x||at.y<fall.bounds.min.y||at.y>fall.bounds.max.y)continue;
     foreach(var part in cascade.GetComponentsInChildren<Renderer>())part.forceRenderingOff=true;
    }
   }
   // Only the sheltered part of the bank is cave. Leave the sign and waterfall in front.
   foreach(var r in root.GetComponentsInChildren<SpriteRenderer>())
    if(r.name.StartsWith("Fern_")&&r.bounds.center.x>floor.min.x)r.enabled=false;
   float x=floor.min.x-.35f, y=floor.max.y, width=floor.size.x+.85f;
   var cave=new GameObject("Cavern threshold scenery").transform;
   cave.SetParent(root,false);
   SceneryPalette.Place(cave,"Beyond the falls",palette.cavern,new Rect(x,y,width,10),-17);
   for(int i=0;i<6;i++){
    float top=y+4.7f+.28f*Mathf.Sin(i*2.4f);
    SceneryPalette.Place(cave,"Rock lip",palette.ceiling,new Rect(x+2*i,top,2,2),-12);
    for(int j=1;j<=5;j++)SceneryPalette.Place(cave,"Overhang",palette.rock,new Rect(x+2*i,top+2*j,2,2),-13);
   }
   SceneryPalette.Place(cave,"Blue mineral seam",palette.crystal,new Rect(floor.min.x+4,y,1.4f,1.1f),-7);
  }
 }
 public void SetArt(bool value){PreviewSession.NewArt=value;if(Overlay==null)return;Overlay.SetActive(value);for(int i=0;i<hidden.Length;i++)if(hidden[i]!=null)hidden[i].enabled=value?false:originals[i];room.view.backgroundColor=value?new Color(.38f,.57f,.60f):background;}
 void LateUpdate(){if(Overlay==null)return;var k=PreviewSession.Library?Keyboard.current:null;if(k!=null&&k.f8Key.wasPressedThisFrame)SetArt(!ShowingNew);if(ShowingNew){foreach(var r in hidden)if(r!=null)r.enabled=false;}}
 void OnGUI(){if(!PreviewSession.Library||Overlay==null||GetComponent<PreviewTour>()?.enabled==true)return;var matrix=GUI.matrix;var color=GUI.color;var depth=GUI.depth;GUI.matrix=Matrix4x4.identity;GUI.color=Color.white;GUI.depth=-1000;var old=GUI.skin.font;if(library.font!=null)GUI.skin.font=library.font;float y=Screen.height-88;GUI.Box(new Rect(12,y,390,38),"");if(GUI.Button(new Rect(20,y+5,145,28),ShowingNew?"查看原版 F8":"查看新美術 F8"))SetArt(!ShowingNew);GUI.Label(new Rect(174,y+8,220,28),"第二區美術預覽｜原路線");GUI.skin.font=old;GUI.matrix=matrix;GUI.color=color;GUI.depth=depth;}
}
}
