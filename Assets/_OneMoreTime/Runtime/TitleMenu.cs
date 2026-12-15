using UnityEngine;

namespace OneMoreTime {
// 960 x 540 logical canvas shared with the in-game journal.
internal static class TitleMenu {
 static readonly Color Deep = new Color32(12,34,41,246);
 static readonly Color Teal = new Color32(23,56,62,245);
 static readonly Color Light = new Color32(43,83,84,255);
 static readonly Color Line = new Color32(85,121,118,255);
 static readonly Color Paper = new Color32(255,245,215,255);
 static readonly Color Gold = new Color32(255,205,112,255);
 static readonly Color Shadow = new Color(0,.04f,.08f,.45f);
 static readonly Color[] Accent = { new Color32(150,221,142,255),new Color32(104,210,242,255),
  new Color32(167,167,243,255),new Color32(241,155,123,255),new Color32(251,183,214,255) };
 const TextAnchor Left = TextAnchor.MiddleLeft, Center = TextAnchor.MiddleCenter, Right = TextAnchor.MiddleRight;

 // Pixel silhouettes follow the same order as the six home actions.
 static readonly string[][] Icons = {
  new[]{"..#.......","..##......","..####....","..######..","..########","..########","..######..","..####....","..##......","..#......."},
  new[]{"....#.....",".########.","##########",".########.","....#.....","#########.","##########","#########.","....#.....","....#....."},
  new[]{"...####...","...#..#...","##########","#........#","#...##...#","#..#..#..#","#..#..#..#","#...##...#","#........#","##########"},
  new[]{"##########","#........#","#.##.....#","#.##..#..#","#....###.#","#.#.######","##########","##########","#........#","##########"},
  new[]{"..........","#.......#.","####.####.","#..###..#.","#...#...#.","#...#...#.","#...#...#.","####.####.","...###....",".........."},
  new[]{"..##......","##########","..##......","..........","......##..","##########","......##..","..........","...##.....","##########"}
 };
 static void Icon(int index,float x,float y,Color tint) {
  var rows=Icons[index];
  for(int row=0;row<rows.Length;row++){
   for(int i=0;i<rows[row].Length;){
    if(rows[row][i]!='#'){i++;continue;}
    int start=i;
    while(i<rows[row].Length&&rows[row][i]=='#')i++;
    GameUI.Panel(new Rect(x+start*2,y+row*2,(i-start)*2,2),tint);
   }
  }
 }
 static bool Hot(Rect r,int focus,int id) => focus>=0 ? id==focus : r.Contains(Event.current.mousePosition);
 static bool Click(Rect r) => GUI.Button(r,GUIContent.none,GUIStyle.none);
 static void Tile(Rect r,Color fill,Color edge) {
  GameUI.Panel(new Rect(r.x+2,r.y+4,r.width,r.height),Shadow);
  GameUI.Panel(r,edge);
  GameUI.Panel(new Rect(r.x+1,r.y+1,r.width-2,r.height-2),fill);
 }
 static void Arrow(float x,float y,Color tint) {
  for(int i=-3;i<=3;i++)GameUI.Panel(new Rect(x-Mathf.Abs(i)*2,y+i*2,4,2),tint);
 }
 static bool Action(Rect r,int id,string text,int focus) {
  bool active = Hot(r,focus,id);
  bool primary = id==0;
  Tile(r,primary ? (active?Paper:Gold) : (active?Light:Deep), primary?Paper:active?Gold:Line);
  var ink=primary?Deep:Paper;
  Icon(id,r.x+16,r.center.y-10,primary?Deep:Gold);
  GameUI.Text(new Rect(r.x+48,r.y,r.width-(primary?132:54),r.height),text,primary?23:id==1?19:16,ink,Left);
  if(primary && focus<=0)GameUI.Key(new Rect(r.xMax-79,r.center.y-14,62,26),"Enter",true);
  if(id==1)Arrow(r.xMax-22,r.center.y-1,Gold);
  return Click(r);
 }
 public static int Home(Texture2D artwork,Texture2D logo,Material material,bool en,int focus) {
  // A narrow Game view gets the landscape above the actions so the goat stays in frame.
  var matrix=GUI.matrix;
  float w=Screen.width,h=Screen.height;
  bool stacked=w<h*1.28f;
  float banner=stacked?Mathf.Min(h*.53f,w*.72f):h;
  GUI.matrix=Matrix4x4.identity;
  if(stacked)GameUI.Panel(new Rect(0,0,w,h),new Color32(14,41,49,255));
  if(artwork)GUI.DrawTexture(new Rect(0,0,w,banner),artwork,ScaleMode.ScaleAndCrop);
  GUI.matrix=stacked?Matrix4x4.Scale(Vector3.one*(w/960f)):matrix;
  if(logo && material) {
   // Draw the wordmark directly from the cover, excluding the bright mountain to its right.
   if(Event.current.type==EventType.Repaint) {
    void DrawBand(int top,int bottom,int right) {
     const float scale = .44f;
     var uv = new Rect(64f/1408f,(1117f-bottom)/1117f,(right-64f)/1408f,(bottom-top)/1117f);
     var dst = new Rect(49,20+(top-225)*scale,(right-64)*scale,(bottom-top)*scale);
     Graphics.DrawTexture(dst,logo,uv,0,0,0,0,Color.white,material);
    }
    DrawBand(225,257,474);
    DrawBand(257,420,515);
    DrawBand(420,568,532);
    DrawBand(568,675,627);
   }
  } else GameUI.Text(new Rect(52,40,360,164),"Goat Top\nAdventure",50,Paper,Left);
  if(stacked) {
   float scale=Mathf.Min(w/426f,(h-banner)/318f);
   GUI.matrix=Matrix4x4.TRS(new Vector3(w/2-243*scale,(h+banner)/2-371*scale,0),Quaternion.identity,Vector3.one*scale);
  }
  GameUI.Text(new Rect(54,232,154,26),en?"CAMPAIGN":"主線旅程",16,Gold,Left);
  GameUI.Panel(new Rect(166,246,111,1),Line);
  GameUI.Text(new Rect(279,232,154,26),en?"5 areas   ·   15 rooms":"5 大區   ·   15 關",14,Paper,Right);
  int result=-1;
  if(Action(new Rect(52,268,382,57),0,en?"Start Campaign":"開始旅程",focus))result=0;
  if(Action(new Rect(52,335,382,46),1,en?"Choose Level":"選擇關卡",focus))result=1;
  GameUI.Panel(new Rect(52,400,382,1),Line);
  if(Action(new Rect(52,418,186,41),2,"能力練習",focus))result=2;
  if(Action(new Rect(248,418,186,41),3,"素材展示",focus))result=3;
  if(Action(new Rect(52,469,186,41),4,en?"Controls":"操作說明",focus))result=4;
  if(Action(new Rect(248,469,186,41),5,"遊戲設定",focus))result=5;
  GUI.matrix=matrix;
  return result;
 }

 static void PageHeader(string title,int icon) {
  GameUI.Shade();
  Tile(new Rect(52,22,856,496),Deep,Line);
  GameUI.Panel(new Rect(53,22,854,3),Gold);
  Icon(icon,80,53,Gold);
  GameUI.Text(new Rect(116,36,546,52),title,28,Paper,Left);
  GameUI.Panel(new Rect(80,96,800,1),Line);
 }
 public static bool Back(int focus,int backIndex) {
  var rect=new Rect(738,42,142,38);
  bool active=Hot(rect,focus,backIndex);
  Tile(rect,active?Light:Teal,active?Gold:Line);
  GameUI.Text(new Rect(754,42,66,38),"返回",16,Paper,Left);
  GameUI.Key(new Rect(825,48,43,24),"Esc");
  return Click(rect);
 }
 public static int Campaign(Texture2D[] previews,bool en,int focus) {
  PageHeader(en?"Campaign":"主線旅程",1);
  GameUI.Text(new Rect(80,99,288,34),en?"Play from this area":"從此區開始主線",15,Gold,Left);
  GameUI.Text(new Rect(393,99,487,34),en?"Jump to a room for practice":"直接進入單一關卡練習",15,GameUI.Mint,Left);
  int result=-1;
  for(int i=0;i<5;i++) {
   float y=136+i*74;
   var row=new Rect(80,y,296,64);
   int area=i*4;
   bool hot=Hot(row,focus,area);
   Tile(row,hot?Light:Teal,hot?Gold:Line);
   GameUI.Panel(new Rect(row.x,y,4,64),Accent[i]);
   GameUI.Text(new Rect(97,y,38,64),"0"+(i+1),18,Accent[i],Left);
   GameUI.Text(new Rect(138,y,204,64),AreaArrival.NameOf(i),18,Paper,Left);
   Arrow(354,y+31,Gold);
   if(Click(row))result=area;
   for(int j=0;j<3;j++) {
    int id=area+1+j;
    var r=new Rect(393+j*165,y,157,64);
    var photo=previews[i*3+j];
    bool selected=Hot(r,focus,id);
    Tile(r,Teal,selected?Gold:Line);
    int inset=selected?3:1;
    if(photo)GUI.DrawTexture(new Rect(r.x+inset,y+inset,r.width-inset*2,64-inset*2),photo,ScaleMode.ScaleAndCrop);
    var tag=new Rect(r.x+inset,y+64-inset-22,38,22);
    GameUI.Panel(tag,selected?Gold:Deep);
    GameUI.Text(tag,(i+1)+"-"+(j+1),15,selected?Deep:Paper,Center);
    if(Click(r))result=id;
   }
  }
  return result;
 }
 public static int Practice(Texture2D[] modules,bool en,int focus) {
  PageHeader("能力練習",2);
  GameUI.Text(new Rect(80,99,800,34),en?"Each practice room includes the abilities from earlier areas.":"每間練習室都能使用先前區域的能力。",15,GameUI.Mint,Left);
  int result=-1;
  for(int i=0;i<modules.Length;i++) {
   var r=new Rect(80,136+i*74,800,64);
   bool hot=Hot(r,focus,i);
   Tile(r,hot?Light:Teal,hot?Gold:Line);
   GameUI.Panel(new Rect(80,r.y,4,64),Accent[i]);
   if(modules[i])GUI.DrawTexture(new Rect(96,r.y+7,50,50),modules[i],ScaleMode.ScaleToFit);
   GameUI.Text(new Rect(166,r.y,382,64),GameStructure.Abilities[i],20,Paper,Left);
   GameUI.Text(new Rect(550,r.y,267,64),AreaArrival.NameOf(i),16,Accent[i],Right);
   Arrow(856,r.y+31,Gold);
   if(Click(r))result=i;
  }
  return result;
 }
 static readonly GameAction[] ControlsOrder={GameAction.MoveLeft,GameAction.Jump,GameAction.MoveDown,GameAction.Interact,
  GameAction.Shutter,GameAction.RecordReplay,GameAction.ReplayDirection,GameAction.Flashlight,GameAction.Filter,GameAction.Retry,GameAction.Pause};
 static readonly string[] EnglishHints={"Move left or right","Jump. Release early for a shorter jump.","Drop through a one-way platform","Interact","Take a photo and leave a still copy",
  "Hold to record. Tap to save, rewind or replay.","Tap to reverse playback. Hold to pause it.","Clear nearby mist with Photoflash","Switch between past and present","Retry with your saved memories","Pause and open the journal"};
 static readonly string[] ChineseHints={"左右移動","跳躍，提早放開可短跳","向下穿過單向平台","與物件互動","拍照並留下定格分身",
  "長按錄影，短按保存並回溯或播放","短按切換回放方向，按住暫停回放","使用閃光驅散附近的迷霧","切換現在與過去","保留記憶重試","暫停並打開旅人手冊"};
 public static void Controls(bool en) {
  PageHeader(en?"Controls":"操作說明",4);
  for(int i=0;i<ControlsOrder.Length;i++){
   float y=111+35*i;
   var action=ControlsOrder[i];
   string key=KeyBindings.Label(action);
   if(action==GameAction.MoveLeft)key+=" / "+KeyBindings.Label(GameAction.MoveRight);
   if(action==GameAction.MoveDown)key+=" + "+KeyBindings.Label(GameAction.Jump);
   if(action==GameAction.Pause)key+=" / Tab";
   GameUI.Key(new Rect(80,y,166,26),key);
   GameUI.Text(new Rect(268,y,612,27),en?EnglishHints[i]:ChineseHints[i],16,Paper,Left);
  }
 }
}
}
