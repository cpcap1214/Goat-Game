using UnityEngine;
using UnityEngine.InputSystem;
using OneMoreTime;
using System.Linq;
namespace Area05ArtPreview{
[DefaultExecutionOrder(1200)]
public sealed class PreviewRoomStyle:MonoBehaviour{
 public GameObject Overlay{get;private set;}
 public bool ShowingNew=>PreviewSession.NewArt;
 FirstCrossing crossing;
 Strata strata;SurfaceMix surfaces;
 ChapterOneRoom flow;
 Transform snow,past,range;
 SpriteRenderer[] peaks;
 Renderer[] originals;
 bool[] wasHidden;
 FifthSkin[] skins;OutletVisual[] outlets;
 public void Apply(RoomStyle style,PreviewLibrary library){
  flow=GetComponent<ChapterOneRoom>();flake=library.flake;petal=library.petal;
  originals=style.hiddenRoots.Select(p=>ArtPath.Resolve(transform,p).GetComponent<SpriteRenderer>()).ToArray();

  strata=new Strata(transform);
  Overlay=Instantiate(style.overlay,transform,false);
  snow=Overlay.transform.Find("Snow");past=Overlay.transform.Find("Sakura");
  if(style.sceneName=="Area05_Room01"){
   var art=GetComponentsInChildren<SpriteRenderer>(true);
   var span=art.Single(r=>r.name=="Suspension bridge fragment"&&r.transform.parent.name.StartsWith("Past bridge"));
   originals=originals.Concat(art.Where(r=>r==span||r.name=="Broken hanging plank"||r.name=="Broken rope post")).Distinct().ToArray();
   crossing=new FirstCrossing(span,snow,past);
  }
  if(style.sceneName=="Area05_Room03")DressClimb();
  wasHidden=originals.Select(x=>x.forceRenderingOff).ToArray();
  range=Overlay.transform.Find("Distant peaks");peaks=range.GetComponentsInChildren<SpriteRenderer>();
  outlets=Overlay.GetComponentsInChildren<OutletVisual>(true);skins=Overlay.GetComponentsInChildren<FifthSkin>(true);
  foreach(var s in skins)s.Bind(transform);
  surfaces=new SurfaceMix(transform);
  SetArt(PreviewSession.NewArt);
 }
 void DressClimb(){
  var upper=transform.Find("Upper half managed");
  if(!upper)return;
  // Only show the directions when there is a landing beneath them.
  RouteSign(upper.Find("Scenery/Go left"),snow);
  RouteSign(upper.Find("Scenery/Continue right"),past);
  // In the past the painted ripple line is below the frozen surface.
  foreach(Transform prop in past)
   if((prop.name=="TreeBroad"||prop.name=="PetalMound")&&prop.position.y>85&&prop.position.x>83)
    prop.position+=Vector3.down*.38f;
  var wedge=upper.Find("Terrain/Spiked hanging wedge");
  var mesh=wedge?wedge.GetComponent<MeshFilter>():null;
  for(int era=0;era<2;era++){
   var parent=era==0?snow:past;
   // Enclosed space between contour 15 and the underside of the river.
   strata.PlaceRock(parent,"River foundation",new Rect(83.2f,73,10.8f,6),era,-1);
   if(!mesh||!mesh.sharedMesh)continue;
   var face=mesh.GetComponent<MeshRenderer>();
   var b=face.bounds;
   strata.PlaceRock(parent,"Suspended rock",new Rect(b.min,b.size),era,face.sortingOrder,mesh);
   if(era==0)originals=originals.Append(face).ToArray();
  }
 }
 void RouteSign(Transform sign,Transform era){
  if(!sign||!sign.TryGetComponent<SpriteRenderer>(out var source))return;
  var copy=new GameObject(sign.name).AddComponent<SpriteRenderer>();
  copy.transform.SetPositionAndRotation(sign.position,sign.rotation);
  copy.transform.localScale=sign.lossyScale;
  copy.transform.SetParent(era,true);
  copy.sprite=source.sprite;
  copy.sharedMaterial=source.sharedMaterial;
  copy.flipX=source.flipX;
  copy.sortingOrder=source.sortingOrder;
  originals=originals.Append(source).ToArray();
 }
 public void SetArt(bool value){
  PreviewSession.NewArt=value;Overlay.SetActive(value);strata.Show(value);surfaces.Show(value);
  for(int i=0;i<originals.Length;i++)originals[i].forceRenderingOff=value||wasHidden[i];
  if(value)Sync();
 }
 void Sync(){
  crossing?.Sync();
  bool old=flow.Past;
  if(snow.gameObject.activeSelf==old)snow.gameObject.SetActive(!old);
  if(past.gameObject.activeSelf!=old)past.gameObject.SetActive(old);
  var cam=flow.room.view;
  var p=cam.transform.position;
  range.position=new Vector3(Mathf.Round(p.x*.91f*32)/32,Mathf.Round((p.y-cam.orthographicSize*.98f)*32)/32,0);
  foreach(var r in peaks)r.color=old?new Color(1,.68f,.76f,.60f):new Color(.76f,.9f,1,.69f);
  foreach(var o in outlets)o.gameObject.SetActive(flow.landscape.dam.pastFlows[o.index].activeSelf);
  foreach(var s in skins)s.Sync();
 }
 public Sprite flake,petal;
 SpriteRenderer[] motes;
 public void Sample(float time){
  if(motes==null){
   motes=new SpriteRenderer[38];
   for(int i=0;i<motes.Length;i++){
    var r=new GameObject("Drift").AddComponent<SpriteRenderer>();r.transform.SetParent(Overlay.transform,false);
    r.sharedMaterial=peaks[0].sharedMaterial;r.sortingOrder=-9;motes[i]=r;
   }
  }
  var cam=flow.room.view;float h=cam.orthographicSize*2,w=h*cam.aspect;
  for(int i=0;i<motes.Length;i++){
   var r=motes[i];r.sprite=flow.Past?petal:flake;
   r.color=new Color(1,1,1,.58f);r.transform.localScale=Vector3.one*(.26f+.08f*(i%3));
   r.transform.position=(Vector3)(Vector2)cam.transform.position+new Vector3(Mathf.Repeat(i*13.37f+Mathf.Sin(time+i)*.4f,w)-w/2,Mathf.Repeat(i*7.13f-time*(.6f+i%4*.14f),h)-h/2,0);
  }
 }
 void LateUpdate(){
  if(!Overlay)return;
  if(PreviewSession.Library&&Keyboard.current!=null&&Keyboard.current.f8Key.wasPressedThisFrame)SetArt(!ShowingNew);
  if(ShowingNew){Sync();if(!PreviewSession.Library)Sample(Time.time);}
 }
 void OnDestroy(){crossing?.Dispose();surfaces?.Dispose();strata?.Dispose();if(originals!=null)for(int i=0;i<originals.Length;i++)if(originals[i])originals[i].forceRenderingOff=wasHidden[i];}
}}
