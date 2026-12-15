using System.Linq;using UnityEngine;using UnityEngine.InputSystem;using OneMoreTime;namespace Area01ArtPreview{
[DefaultExecutionOrder(900)]public sealed class PreviewRoomStyle:MonoBehaviour{
 public GameObject Overlay{get;private set;}public bool ShowingNew=>PreviewSession.NewArt;public int HiddenCount=>hidden.Length;
 SpriteRenderer[] hidden=new SpriteRenderer[0];bool[] originals;Color background;MainRoom room;PreviewLibrary library;RoomStyle style;
 public void Apply(RoomStyle data,PreviewLibrary source){room=GetComponent<MainRoom>();library=source;style=data;background=room.view.backgroundColor;var old=data.hiddenRoots.Select(p=>transform.Find(p)).Where(t=>t!=null).SelectMany(t=>t.GetComponentsInChildren<SpriteRenderer>(true)).Distinct().ToArray();hidden=old;originals=old.Select(r=>r.enabled).ToArray();Overlay=Instantiate(data.overlay,transform);Overlay.name="Area01 visual overlay (no collision)";foreach(var bg in Overlay.GetComponentsInChildren<PreviewBackdrop>(true))bg.view=room.view;SeatFoliage();SetArt(PreviewSession.NewArt);}
 // The one-way ledges have tall visual columns. Keep foliage out of their faces.
 void SeatFoliage(){
  var props=Overlay.GetComponentsInChildren<SpriteRenderer>().Where(r=>r.transform.parent.name.StartsWith("Grounded forest dressing"));
  foreach(var r in props){
   var b=r.bounds;
   if(style.sceneName=="Main_Room01"){
    if(b.center.x>58 && b.min.y<3) r.enabled=false;
    else if(b.max.x>34.8f && b.center.x<35) r.transform.position+=Vector3.left*(b.max.x-34.7f);
    else if(b.min.y>9 && b.min.y<10 && b.max.x>63.2f) r.transform.position+=Vector3.left*(b.max.x-63.1f);
   }else if(style.sceneName=="Main_Room03"){
    if(b.min.y<1) r.enabled=false;
    else if(b.min.y<3) {
     // Move the buried fern to the exposed crown, clear of the upper route.
     r.transform.position+=new Vector3(6.5f-b.center.x,31f-b.min.y,0);
    }else if(b.min.y>21 && b.min.y<23) r.transform.position+=Vector3.left*(b.max.x-20.95f);
    else if(b.min.y>38 && b.center.x>=28) r.enabled=false;
   }
  }
 }
 public void SetArt(bool value){PreviewSession.NewArt=value;if(Overlay==null)return;Overlay.SetActive(value);for(int i=0;i<hidden.Length;i++)if(hidden[i]!=null)hidden[i].enabled=value?false:originals[i];room.view.backgroundColor=value?new Color(.49f,.69f,.72f):background;}
 void LateUpdate(){if(Overlay==null)return;var k=PreviewSession.Library?Keyboard.current:null;if(k!=null&&k.f8Key.wasPressedThisFrame)SetArt(!ShowingNew);if(ShowingNew){foreach(var r in hidden)if(r!=null)r.enabled=false;}}
 void OnGUI(){if(!PreviewSession.Library||Overlay==null||GetComponent<PreviewTour>()?.enabled==true)return;var matrix=GUI.matrix;var color=GUI.color;var depth=GUI.depth;GUI.matrix=Matrix4x4.identity;GUI.color=Color.white;GUI.depth=-1000;var old=GUI.skin.font;if(library.font!=null)GUI.skin.font=library.font;float y=Screen.height-88;GUI.Box(new Rect(12,y,390,38),"");if(GUI.Button(new Rect(20,y+5,145,28),ShowingNew?"查看原版 F8":"查看新美術 F8"))SetArt(!ShowingNew);GUI.Label(new Rect(174,y+8,220,28),"第一區美術預覽｜原路線");GUI.skin.font=old;GUI.matrix=matrix;GUI.color=color;GUI.depth=depth;}
}
}
