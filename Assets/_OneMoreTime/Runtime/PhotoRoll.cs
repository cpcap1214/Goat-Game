using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace OneMoreTime {
// The album is independent of the rewind buffer, deaths and checkpoint retries.
public sealed class PhotoRoll {
 public const int Capacity=8;
 public const float SaveInterval=2f;
 public sealed class Shot {
  public readonly byte[] jpeg;
  public readonly int number,slot;
  public readonly Vector2 position;
  public readonly bool summit;
  public Shot(byte[] jpeg,int number,int slot,Vector2 position,bool summit){
   this.jpeg=jpeg;this.number=number;this.slot=slot;this.position=position;this.summit=summit;
  }
 }
 static PhotoRoll current;
 public static PhotoRoll Current=>current??(current=new PhotoRoll());
 public static void Clear()=>current=null;

 readonly List<Shot> pictures=new List<Shot>(Capacity+1);
 public IReadOnlyList<Shot> Pictures=>pictures;
 public Shot Winner{get;private set;}
 public string Folder{get;private set;}
 readonly float interval;
 public PhotoRoll(float interval=SaveInterval){this.interval=Mathf.Max(0,interval);}
 int serial;
 float nextTime;
 bool finished;

 // Render the world before the new echo, shutter blades, HUD or white flash.
 public bool Capture(Camera camera,bool summit=false){
  if(finished||(!summit&&Time.unscaledTime<nextTime)||!camera)return false;
  try{
   byte[] image=Photograph(camera);
   if(image==null||image.Length==0)return false;
   var shot=new Shot(image,++serial,GameStructure.Slot(camera.gameObject.scene.name),camera.transform.position,summit);
   pictures.Add(shot);
   if(pictures.Count>Capacity)Trim();
   finished=summit;
   nextTime=Time.unscaledTime+interval;
   Save(image,serial.ToString("D4")+(summit?"-summit":"")+".jpg");
   return true;
  }catch(Exception e){
   Debug.LogWarning("Camera photo unavailable. "+e.Message);
   return false;
  }
 }

 static byte[] Photograph(Camera camera){
  if(SystemInfo.graphicsDeviceType==GraphicsDeviceType.Null)return null;
  const int width=960,height=540;
  var surface=RenderTexture.GetTemporary(width,height,24,RenderTextureFormat.ARGB32);
  var previous=RenderTexture.active;
  var rect=camera.rect;
  var target=camera.targetTexture;
  Texture2D pixels=null;
  try{
   camera.rect=new Rect(0,0,1,1);
   var request=new RenderPipeline.StandardRequest{destination=surface};
   if(RenderPipeline.SupportsRenderRequest(camera,request))RenderPipeline.SubmitRenderRequest(camera,request);
   else {camera.targetTexture=surface;camera.Render();}
   RenderTexture.active=surface;
   pixels=new Texture2D(width,height,TextureFormat.RGB24,false);
   pixels.ReadPixels(new Rect(0,0,width,height),0,0,false);
   return pixels.EncodeToJPG(86);
  }finally{
   camera.targetTexture=target;
   camera.rect=rect;
   RenderTexture.active=previous;
   RenderTexture.ReleaseTemporary(surface);
   if(pixels)UnityEngine.Object.Destroy(pixels);
  }
 }

 // Prefer distinct areas, then rooms, then camera positions. Keep the latest
 // exposure and retire the older member of the closest pair.
 void Trim(){
  int remove=0;
  float closest=float.MaxValue;
  for(int i=0;i<pictures.Count-1;i++){
   for(int j=i+1;j<pictures.Count;j++){
    var a=pictures[i];var b=pictures[j];
    float separation=b.summit?400:a.slot==b.slot?Mathf.Min(50,Vector2.Distance(a.position,b.position)):
     a.slot/3==b.slot/3?100:200;
    separation+=Mathf.Min(49,b.number-a.number)*.1f;
    if(separation>=closest)continue;
    closest=separation;
    remove=i;
   }
  }
  pictures.RemoveAt(remove);
 }

 public bool Submit(int index){
  if(!finished||Winner!=null||index<0||index>=pictures.Count)return false;
  Winner=pictures[index];
  Save(Winner.jpeg,"Winner.jpg");
  return true;
 }

 void Save(byte[] jpeg,string filename){
  try{
   if(Folder==null){
    string root=Application.isBatchMode?Application.temporaryCachePath:Application.persistentDataPath;
    if(string.IsNullOrEmpty(root))return;
    Folder=Path.Combine(root,"Photographs",DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,8));
   }
   Directory.CreateDirectory(Folder);
   File.WriteAllBytes(Path.Combine(Folder,filename),jpeg);
  }catch(Exception e){
   // A read-only player can still complete the contest from the in-memory shortlist.
   Debug.LogWarning("Could not archive photograph. "+e.Message);
  }
 }
}
}
