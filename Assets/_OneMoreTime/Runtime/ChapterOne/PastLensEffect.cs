using UnityEngine;
using UnityEngine.Rendering;

namespace OneMoreTime {
public sealed class PastLensEffect {
 public const float Duration=.72f;
 public float Remaining{get;private set;}
 public float PastAmount{get;private set;}
 bool past;
 RenderTexture previous,mask;
 Material lens;

 // Render the outgoing world once, before colliders and art change. HUD stays live.
 public void Capture(Camera camera){
  if(camera==null||!camera.isActiveAndEnabled||SystemInfo.graphicsDeviceType==GraphicsDeviceType.Null)return;
  if(!lens){
   var shader=Resources.Load<Shader>("EraLens");
   if(!shader||!shader.isSupported)return;
   lens=new Material(shader);
  }
  int w=Mathf.Clamp(camera.pixelWidth,320,1920),h=Mathf.RoundToInt(w*9f/16);
  if(!previous||previous.width!=w){
   Release();
   previous=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32);
   mask=new RenderTexture(w,h,0,RenderTextureFormat.ARGB32);
  }
  var request=new RenderPipeline.StandardRequest{destination=previous};
  var rect=camera.rect;
  try{
   camera.rect=new Rect(0,0,1,1);
   if(RenderPipeline.SupportsRenderRequest(camera,request))RenderPipeline.SubmitRenderRequest(camera,request);
   else Release();
  }finally{camera.rect=rect;}
 }
 public void Switch(bool toPast){past=toPast;Remaining=Duration;}
 public void Reset(){past=false;Remaining=PastAmount=0;Release();}
 public void Tick(float dt){
  Remaining=Mathf.Max(0,Remaining-dt);
  PastAmount=Mathf.MoveTowards(PastAmount,past?1:0,dt/Duration);
  if(Remaining==0&&previous)Release();
 }
 void Release(){
  if(previous)Object.Destroy(previous);
  if(mask)Object.Destroy(mask);
  previous=mask=null;
 }
 public void Dispose(){Release();if(lens)Object.Destroy(lens);}
 public void Draw(){
  if(!previous||Remaining<=0||Event.current.type!=EventType.Repaint)return;
  float t=1-Remaining/Duration;
  float angle=90*(1-Mathf.SmoothStep(0,1,t/.52f));
  float radius=Mathf.Lerp(216,630,Mathf.SmoothStep(0,1,Mathf.InverseLerp(.61f,1,t)));
  Vector2 pivot=new Vector2(365,-315);
  Vector2 center=pivot+(Vector2)(Quaternion.Euler(0,0,angle)*(new Vector2(480,270)-pivot));
  lens.SetVector("_Circle",new Vector4(center.x,540-center.y,radius,angle*Mathf.Deg2Rad));
  var active=RenderTexture.active;
  Graphics.Blit(previous,mask,lens);
  RenderTexture.active=active;
  GUI.DrawTexture(new Rect(0,0,960,540),mask);
 }
}
}
