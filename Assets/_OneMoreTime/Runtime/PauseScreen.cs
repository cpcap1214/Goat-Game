using UnityEngine;

namespace OneMoreTime {
public sealed class PauseScreen {
 public enum Command { None, Resume, Reset, Retry }
 static readonly string[] EnglishTabs = { "Snap", "Rec", "Rev", "Flash", "Lens" };
 static readonly string[] Tabs = { "定格", "錄影", "倒放", "閃光", "濾鏡" };
 static readonly CameraModules[] Modules = {
  CameraModules.Shutter, CameraModules.Replay, CameraModules.AdvancedReplay,
  CameraModules.Flashlight, CameraModules.PastLens
 };
 static readonly string[] Artwork = {
  AbilityArt.ShutterCamera, AbilityArt.ReplayTape, AbilityArt.ArcaneReplayTape,
  AbilityArt.FlashModule, AbilityArt.PastLens
 };
 int selected = -1;
 enum Page { Guide, Combinations, Map }
 Page page;
 float turnedAt=-1;
 void Turn(Page next){page=next;turnedAt=Time.unscaledTime;}
 int pending=-1;
 public void QueueLesson(int index){pending=index;}
 public bool BeginLesson(Component owner){
  if(pending<0)return false;
  Turn(Page.Guide);
  Inspect(CameraEquipment.For(owner),pending);
  pending=-1;
  return true;
 }
 CameraModules previous;
 Texture2D illustration;
 int artIndex = -1;

 public int Selected => selected;
 public void Inspect(CameraModules available, int tab = -1) {
  if (tab >= 0 && tab < Tabs.Length) selected = tab;
  else if (selected < 0 || previous != available) {
   selected = 0;
   for (int i = 0; i < Modules.Length; i++)
    if ((available & Modules[i]) != 0) selected = i;
  }
  previous = available;
 }
 public bool Available => selected >= 0 && (previous & Modules[selected]) != 0;

 public Command Draw(Component owner, KeyBindingMenu controls, string title, bool deaths = false) {
  var equipped = CameraEquipment.For(owner);
  Inspect(equipped);
  GameUI.Shade();
  bool english=GameLanguage.English;
  // Layered paper edges, cloth cover and binding rings on the spine.
  GameUI.Panel(new Rect(33,35,894,474),new Color(.22f,.135f,.084f));
  GameUI.Panel(new Rect(41,41,878,461),new Color(.79f,.69f,.49f));
  GameUI.Frame(new Rect(44, 44, 304, 452));
  GameUI.Frame(new Rect(364, 44, 552, 452));
  for(int i=0;i<7;i++){
   var y=80+62*i;
   GameUI.Panel(new Rect(337,y,38,10),GameUI.Ink);
   GameUI.Panel(new Rect(339,y+1,34,5),GameUI.Gold);
  }
  GameUI.Text(new Rect(68, 64, 256, 46), english?"Field journal":"旅人手冊", 28, GameUI.Gold);
  int slot=GameStructure.Slot(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
  if(slot>=0)title=AreaArrival.NameOf(slot/3)+"  "+(slot/3+1)+"-"+(slot%3+1);
  GameUI.Text(new Rect(68, 111, 256, 29), title, 16, GameUI.Muted);
  GameUI.Divider(68, 147, 256);
  if (GameUI.Button(new Rect(68, 166, 256, 41), "繼續遊戲", true, "Esc/Tab")) return Command.Resume;
  if (GameUI.Button(new Rect(68, 219, 256, 41), "遊戲設定 / Settings")) controls.Open();
  if (GameUI.Button(new Rect(68, 272, 256, 41), "重新挑戰")) return Command.Reset;
  if (GameUI.Button(new Rect(68, 325, 256, 41), "回到主選單")) SceneFlow.Load(0);
  GameUI.Divider(68, 386, 256);
  if (owner is RunManager) {
   if (GameUI.Button(new Rect(68, 411, 256, 41), "保留記憶重試")) return Command.Retry;
  } else {
   CameraEquipment.Draw(new Rect(58, 393, 136, 88), equipped);
   if (deaths) GameUI.PauseDeathCounter(new Vector2(320, 457), MainGameProgress.DeathCount);
   else GameUI.Text(new Rect(190, 418, 134, 36), equipped == CameraModules.None ? "尚無裝備" : "目前裝備", 15, GameUI.Muted, TextAnchor.MiddleRight);
  }
  bool classic=owner is RunManager||owner is NostalgiaChapter;
  if(GameUI.Button(new Rect(390,62,157,35),english?"Abilities":"技能教學",page==Page.Guide))Turn(Page.Guide);
  if(!classic&&GameUI.Button(new Rect(555,62,176,35),english?"Combinations":"技能搭配",page==Page.Combinations))Turn(Page.Combinations);
  if(GameUI.Button(new Rect(739,62,151,35),english?"Route map":"旅程地圖",page==Page.Map))Turn(Page.Map);
  if(page==Page.Map){DrawMap();PageTurn();return Command.None;}
  string[] tabs = GameLanguage.English ? EnglishTabs : Tabs;
  for (int i = 0; i < tabs.Length; i++) {
   if (GameUI.Button(new Rect(390 + 102*i, 114, 92, 37), tabs[i], selected == i))
    Inspect(equipped, i);
  }
  GameUI.Text(new Rect(390, 157, 380, 22), Available ? "本關可用" : "本關尚不可用 · 預覽", 15,
   Available ? GameUI.Mint : GameUI.Muted, TextAnchor.MiddleLeft);
  if (artIndex != selected) {
   illustration = AbilityArt.Texture(Artwork[selected]);
   artIndex = selected;
  }
  if (illustration != null) GUI.DrawTexture(new Rect(783, 158, 108, 96), illustration, ScaleMode.ScaleToFit);
  if(page==Page.Guide)DrawLesson(classic);
  else DrawCombination(english);
  PageTurn();
  return Command.None;
 }

 void PageTurn(){
  float t=Mathf.SmoothStep(0,1,(Time.unscaledTime-turnedAt)/.22f);
  if(t>=1)return;
  float x=Mathf.Lerp(898,369,t);
  GameUI.Panel(new Rect(x,49,12,440),new Color(.97f,.89f,.67f,.24f*(1-t)));
  GameUI.Panel(new Rect(x+12,49,5,440),new Color(0,0,0,.23f*(1-t)));
 }
 static void DrawMap(){
  int slot=GameStructure.Slot(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
  bool en=GameLanguage.English;
  GameUI.Text(new Rect(390,116,500,38),slot<0?(en?"Campaign routes":"主線路徑"):(en?"You are here   ":"目前位置   ")+AreaArrival.NameOf(slot/3)+"  "+(slot/3+1)+"-"+(slot%3+1),20,GameUI.Gold);
  for(int area=0;area<5;area++){
   float y=172+area*61;
   if(slot>=0&&area==slot/3)GameUI.Panel(new Rect(383,y-6,513,49),new Color(.12f,.25f,.22f));
   GameUI.Text(new Rect(395,y,222,36),AreaArrival.NameOf(area),17,GameUI.Cream,TextAnchor.MiddleLeft);
   GameUI.Panel(new Rect(657,y+17,180,2),GameUI.Border);
   for(int room=0;room<3;room++){
    bool here=area*3+room==slot;
    Rect r=new Rect(625+91*room,y,65,36);
    GameUI.Panel(r,here?GameUI.Gold:GameUI.Border);
    GameUI.Text(r,(area+1)+"-"+(room+1),16,here?GameUI.Ink:GameUI.Cream,TextAnchor.MiddleCenter);
   }
  }
 }
 void DrawCombination(bool en){
  string q=Key(GameAction.RecordReplay),j=Key(GameAction.Shutter),f=Key(GameAction.Filter);
  string shift=Key(GameAction.ReplayDirection),flash=Key(GameAction.Flashlight);
  switch(selected){
   case 0:
    if(en)Lesson("Two plates, one goat",$"Stand on a plate and press {j} to leave a copy.",$"Hold {q} to record a walk to a second plate.","Save, rewind and replay. Cross while both plates are held.","A new snapshot replaces only the still copy. Your recording stays saved.");
    else Lesson("一隻山羊，兩塊踏板",$"站在第一塊踏板上按 {j} 留下定格分身。",$"長按 {q} 開始錄影，走到另一塊踏板並停留。","保存並回溯後播放，趁兩塊踏板同時壓住時通過。","再次定格只會取代原來的定格分身，錄影仍會保留。");
    break;
   case 1:
    if(en)Lesson("Time a crossing",$"Hold {q} and wait on a switch for several seconds.",$"Tap {q} to rewind. Get ready by the platform.",$"Tap {q} again to start the replay and the platform.","Record up to ten seconds. Keep the mechanism in view while recording.");
    else Lesson("配合移動平台",$"長按 {q}，踩住開關並等幾秒鐘。",$"短按 {q} 回溯，先移動到平台旁準備。",$"再按 {q} 播放，分身踩下開關時跳上平台。","最多可錄十秒，等待也會錄下。錄影時讓機關留在畫面內。");
    break;
   case 2:
    if(en)Lesson("Extend a replay",$"Tap {shift} to reverse the recorded route.",$"Hold {shift} to pause on the pressure plate.",$"Leave a still copy with {j}, then resume playback.","Reversing changes the order of the recorded positions. The world keeps moving.");
    else Lesson("讓分身多停一會兒",$"短按 {shift}，讓分身沿著錄影路線倒退。",$"分身到達踏板時按住 {shift} 暫停。",$"按 {j} 留下定格分身，再放開按鍵繼續播放。","倒放改變分身移動的方向，周圍的世界仍會繼續運作。");
    break;
   case 3:
    if(en)Lesson("A light in the mist","Set up a replay to hold the switch before approaching the fog.",$"Press {flash} at the edge of the mist.",$"Use {j} as a step if the ledge is too high.","The light is temporary. Find a safe landing before the fog returns.");
    else Lesson("霧中的落腳點","先錄下踩住開關的動作，讓分身替你維持通路。",$"走到霧邊再按 {flash} 驅霧。",$"平台太高時，跳起按 {j} 留下墊腳點。","閃光只能暫時驅霧，趁視野清晰時先找到下一個安全落腳點。");
    break;
   default:
    if(en)Lesson("Across two eras",$"In the past, record a switch. Tap {q} to save.",$"Press {f} after rewind to return to the present.",$"Tap {q} to play. Watch the ice change as the switch moves.","The halo shows the recorded era. A replay can carry you only in its own era.");
    else Lesson("跨越兩個年代",$"在過去錄下踩踏板的動作，短按 {q} 保存。",$"等回溯結束後按 {f} 回到現在。",$"短按 {q} 播放，觀察過去的水流如何改變現在的冰柱。","光圈內顯示錄影時的年代。分身能操作原年代的機關，只有在同一年代才能載你。");
    break;
  }
 }
 static void Lesson(string title, string first, string second, string third, string tip) {
  GameUI.Text(new Rect(390, 176, 390, 56), title, 23, GameUI.Gold, TextAnchor.MiddleLeft);
  GameUI.Divider(390, 249, 500);
  Step(1, first);
  Step(2, second);
  Step(3, third);
  GameUI.Panel(new Rect(390, 416, 500, 57), new Color(.12f,.25f,.22f));
  GameUI.Panel(new Rect(390, 416, 3, 57), GameUI.Mint);
  GameUI.Text(new Rect(405, 416, 470, 57), tip, 15, GameUI.Mint, TextAnchor.MiddleLeft);
 }
 static void Step(int n, string text) {
  float y = 256 + 50*(n-1);
  GameUI.Text(new Rect(390, y, 34, 50), "0"+n, 15, GameUI.Gold, TextAnchor.MiddleLeft);
  GameUI.Text(new Rect(428, y, 462, 50), text, 17, GameUI.Cream, TextAnchor.MiddleLeft);
 }
 static string Key(GameAction action) => "[" + KeyBindings.Label(action) + "]";
 void DrawLesson(bool classic) {
  string record = Key(GameAction.RecordReplay), direction = Key(GameAction.ReplayDirection);
  string snap = Key(GameAction.Shutter), jump = Key(GameAction.Jump);
  if (GameLanguage.English) {
   switch (selected) {
    case 0:
     Lesson("Make a step in midair", $"Jump with {jump} beside a high ledge.",
      $"Press {snap} as you rise to leave a copy.",
      "Land, jump onto the copy, then jump to the ledge.",
      classic ? $"Press {snap} again to clear your copy." : "Snap earlier for a lower step. The camera also saves a contest photo up to once every two seconds.");
     break;
    case 1:
     Lesson("Hold a plate with a replay", classic ? $"Tap {record} to record." : $"Hold {record} briefly to record, then release.",
      $"Wait on the plate. Tap {record} to save and rewind.",
      $"Tap {record} to replay. Cross while the copy waits.",
      classic ? "After playback, tap Record to clear the memory." : "You have up to 10 seconds. Waiting counts too.");
     break;
    case 2:
     Lesson("Turn a fall into a lift", $"Hold {record}, drop into a pit, then tap {record} to save.",
      $"Tap {direction} to reverse, then {record} to play.",
      $"Hold {direction} to pause the copy and jump onto it.",
      $"Release {direction} to resume. Tap to change direction.");
     break;
    case 3:
     Lesson("Clear the mist", "Move close to the mist.",
      $"Press {Key(GameAction.Flashlight)} to reveal nearby platforms.",
      "Cross before the mist returns.",
      "Wait for the flash to recharge before using it again.");
     break;
    case 4:
     Lesson("Find a route through time", "Look for a safe spot near the broken bridge.",
      $"Press {Key(GameAction.Filter)} to switch eras and check the path.",
      $"Jump with {jump}. You can switch eras in midair.",
      "Save your recording before switching eras.");
     break;
   }
   return;
  }
  switch (selected) {
   case 0:
    Lesson("留下分身，搭出空中踏板", $"靠近高台，按 {jump} 起跳。",
     $"上升到一半時按 {snap}，留下定格分身。",
     "回到地面，跳上分身，再從分身跳到高台。",
     classic ? $"再按 {snap} 清除定格。定格與錄影只能保留一種。" : "早一點按快門，分身就會比較低。快門也會保存參賽照片，每兩秒最多一張。");
    break;
   case 1:
    Lesson("讓分身替你踩住機關", classic ? $"按一下 {record} 開始錄影。" : $"長按 {record} 約 0.25 秒開始錄影，然後放開。",
     $"走到踏板上，等幾秒，再短按 {record} 保存並回到起點。",
     $"短按 {record} 播放，趁分身踩住踏板時通過。",
     classic ? "想重新錄影？播放後再按一次錄影鍵清除記憶。" : "最多錄製 10 秒。等待也會錄進去，記得留足過門時間。");
    break;
   case 2:
    Lesson("把下落變成上升", $"長按 {record} 開始，跳入坑中，落地後短按 {record} 保存。",
     $"短按 {direction} 切換倒放，再短按 {record} 播放。",
     $"分身升到合適高度時按住 {direction}，跳上分身。",
     $"放開 {direction} 就會繼續播放。短按切換方向，長按才會暫停。");
    break;
   case 3:
    Lesson("用閃光照出霧中的路", "先靠近迷霧邊緣，讓要照亮的區域進入閃光範圍。",
     $"按 {Key(GameAction.Flashlight)} 驅散附近的霧，找出落腳點。",
     "趁霧還沒回來，沿著平台前進。",
     "如果霧又聚起來，先站穩，等閃光冷卻後再照一次。");
    break;
   case 4:
    string lens = Key(GameAction.Filter);
    Lesson("在兩個年代之間找路", "遇到斷橋時，先在安全的地面觀察另一個年代的平台。",
     $"按 {lens} 切換年代，確認前方的落腳點。",
     $"按 {jump} 跳過去。需要時可在空中再按 {lens}。",
     "錄影時無法切換年代。先保存錄影，再切換年代。");
    break;
  }
 }
}
}
