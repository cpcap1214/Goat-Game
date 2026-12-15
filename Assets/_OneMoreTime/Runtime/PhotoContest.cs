using UnityEngine;
using UnityEngine.InputSystem;

namespace OneMoreTime {
// Decode only the shortlisted exposures for the summit gallery.
public sealed class PhotoContest {
 readonly PhotoRoll roll;
 readonly Texture2D[] prints;
 readonly Texture2D prize;
 int selected;
 float elapsed;
 bool English=>GameLanguage.English;
 static readonly Color Paper=new Color(1,.955f,.84f);
 const TextAnchor Center=TextAnchor.MiddleCenter;

 public PhotoContest(PhotoRoll album){
  roll=album;
  prints=new Texture2D[roll.Pictures.Count];
  for(int i=0;i<prints.Length;i++){
   var texture=new Texture2D(2,2,TextureFormat.RGB24,false);
   texture.LoadImage(roll.Pictures[i].jpeg,true);
   prints[i]=texture;
  }
  selected=prints.Length-1;
  prize=Resources.Load<Texture2D>("Opening/GTA7Prize");
 }
 public void Dispose(){foreach(var print in prints)if(print)Object.Destroy(print);}
 void Submit(){if(roll.Submit(selected))elapsed=0;}
 public void Tick(){
  elapsed+=Time.unscaledDeltaTime;
  var k=Keyboard.current;
  if(k==null||elapsed<.25f)return;
  bool confirm=k.enterKey.wasPressedThisFrame||k.numpadEnterKey.wasPressedThisFrame;
  if(roll.Winner!=null){
   if(elapsed>1.2f&&(confirm||k.escapeKey.wasPressedThisFrame))SceneFlow.Load(0);
   return;
  }
  if(k.leftArrowKey.wasPressedThisFrame||KeyBindings.WasPressed(GameAction.MoveLeft))selected=(selected+prints.Length-1)%prints.Length;
  if(k.rightArrowKey.wasPressedThisFrame||KeyBindings.WasPressed(GameAction.MoveRight))selected=(selected+1)%prints.Length;
  if(confirm)Submit();
 }
 string Caption(PhotoRoll.Shot shot){
  if(shot.summit)return English?"Last light at the summit":"山頂的最後一道光";
  if(shot.slot<0)return English?"On the trail":"旅途剪影";
  int area=shot.slot/3;
  return AreaArrival.NameOf(area)+"   "+(area+1)+"-"+(shot.slot%3+1);
 }
 static void Print(Rect frame,Texture2D image,Color border,float margin){
  GameUI.Panel(new Rect(frame.x-margin+3,frame.y-margin+5,frame.width+2*margin,frame.height+2*margin),new Color(0,0,0,.38f));
  GameUI.Panel(new Rect(frame.x-margin,frame.y-margin,frame.width+2*margin,frame.height+2*margin),border);
  GUI.DrawTexture(frame,image);
 }
 public void Draw(){
  GameUI.Panel(new Rect(0,0,960,540),new Color(.045f,.052f,.095f,.93f));
  if(roll.Winner!=null){DrawWinner();return;}
  GameUI.Text(new Rect(0,4,960,38),English?"Goat World Photography Contest":"山羊世界攝影大賽",24,GameUI.Gold,Center);
  Print(new Rect(192,53,576,324),prints[selected],Paper,6);
  GameUI.Text(new Rect(0,385,960,30),Caption(roll.Pictures[selected])+"     "+(selected+1)+" / "+prints.Length,16,Paper,Center);
  float left=480-prints.Length*57+5;
  for(int i=0;i<prints.Length;i++){
   var r=new Rect(left+114*i,426+(selected==i?-5:0),104,58.5f);
   Print(r,prints[i],selected==i?GameUI.Gold:GameUI.Border,selected==i?4:2);
   if(GUI.Button(r,GUIContent.none,GUIStyle.none))selected=i;
  }
  GameUI.Text(new Rect(28,495,620,36),English?"Click a photo or use the arrow keys. Press Enter to submit.":"點選照片或用方向鍵挑選，按 Enter 送出參賽作品。",16,GameUI.Cream,TextAnchor.MiddleLeft);
  if(GameUI.Button(new Rect(680,494,250,36),English?"Submit photo":"送出參賽作品",true))Submit();
 }
 void DrawWinner(){
  float t=Mathf.SmoothStep(0,1,elapsed/.7f);
  GameUI.Text(new Rect(0,4,960,28),English?"Goat World Photography Contest":"山羊世界攝影大賽",16,Paper,Center);
  GameUI.Text(new Rect(0,28,960,45),English?"First Prize":"冠軍作品",32,GameUI.Gold,Center);
  for(int i=0;i<5;i++){
   float x=122+Mathf.Sin(i*1.9f)*20,y=115+i*64+Mathf.Sin(elapsed*2+i)*6;
   GameUI.Diamond(x,y,GameUI.Gold);GameUI.Diamond(950-x,y,GameUI.Gold);
  }
  Print(new Rect(160,87+16*(1-t),640,360),prints[selected],Paper,7);
  GameUI.Text(new Rect(160,460,640,26),Caption(roll.Winner),17,GameUI.Cream,Center);
  if(prize)GUI.DrawTexture(new Rect(34,466,54,64),prize,ScaleMode.ScaleToFit);
  GameUI.Text(new Rect(99,482,360,33),English?"You won GTA7!":"恭喜獲得冠軍獎品《GTA7》！",17,GameUI.Gold,TextAnchor.MiddleLeft);
  if(elapsed>1.2f&&GameUI.Button(new Rect(700,484,224,40),English?"Main Menu":"回主選單",true,"Esc"))SceneFlow.Load(0);
 }
}
}
