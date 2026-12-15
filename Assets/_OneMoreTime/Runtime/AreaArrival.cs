using UnityEngine;
using UnityEngine.SceneManagement;

namespace OneMoreTime {
// A short chapter card over the incoming view. Keep scene loading and simulation on their usual clocks.
public sealed class AreaArrival : MonoBehaviour {
 static int previousSlot;
 static readonly string[] EnglishNames={"Forest","Waterfall","Cavern","Mansion","Tundra / Sakura Forest"};
 static readonly Color[] Colors={new Color32(133,207,145,255),new Color32(107,212,223,255),
  new Color32(169,155,247,255),new Color32(255,190,117,255),new Color32(253,179,199,255)};
 int area;
 float clock;
 Font font;
 RewindPlaytest replay;

 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
 static void Listen(){
  previousSlot=-1;
  SceneManager.sceneLoaded-=Arrive;
  SceneManager.sceneLoaded+=Arrive;
 }
 static void Arrive(Scene scene,LoadSceneMode mode){
  if(mode!=LoadSceneMode.Single)return;
  int slot=GameStructure.Slot(scene.name);
  bool crossing=slot>0&&slot%3==0&&previousSlot==slot-1;
  previousSlot=slot;
  if(!crossing||!MainGameProgress.IsMainJourney)return;
  var card=new GameObject("Area arrival").AddComponent<AreaArrival>();
  card.area=slot/3;
  card.replay=FindAnyObjectByType<RewindPlaytest>();
  if(card.replay)card.font=card.replay.font;
  var cave=FindAnyObjectByType<CaveRoom>();
  if(cave)card.font=cave.font;
 }
 public static string NameOf(int area)=>GameLanguage.English?EnglishNames[area]:GameStructure.Parts[area];
 void Update(){
  if(replay&&replay.Paused)return;
  clock+=Time.unscaledDeltaTime;
  if(clock>=2.15f)Destroy(gameObject);
 }
 void OnGUI(){
  if(replay&&replay.Paused)return;
  int depth=GUI.depth;GUI.depth=-50;
  GameUI.Begin(font);
  float alpha=Mathf.SmoothStep(0,1,Mathf.Min(clock/.25f,(2.15f-clock)/.52f));
  float open=Mathf.SmoothStep(0,1,clock/.95f);
  Color tint=Colors[area];tint.a=alpha;
  GameUI.Panel(new Rect(0,0,960,540),new Color(.02f,.04f,.07f,.95f*(1-open)));
  float y=Mathf.Lerp(224,78,open);
  GameUI.Panel(new Rect(264,y,432,86),new Color(.025f,.06f,.08f,.88f*alpha));
  float span=200*Mathf.SmoothStep(0,1,clock/.62f);
  GameUI.Panel(new Rect(480-span,y,span*2,2),tint);
  GameUI.Text(new Rect(270,y+8,420,24),NameOf(area-1)+"   →   0"+(area+1),15,tint,TextAnchor.MiddleCenter);
  GameUI.Text(new Rect(270,y+29,420,48),NameOf(area),30,new Color(1,.96f,.87f,alpha),TextAnchor.MiddleCenter);
  GUI.depth=depth;
 }
}
}
