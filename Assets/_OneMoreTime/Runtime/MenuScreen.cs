using UnityEngine;
using UnityEngine.InputSystem;

namespace OneMoreTime {
public sealed class MenuScreen : MonoBehaviour {
 public Font font;
 public Texture2D artwork, dialogueFrame, goatPortrait;
 public bool ending;
 public enum Page { Home, Campaign, Practice, Controls }
 public Page CurrentPage { get; private set; }
 public int Selection { get; private set; }
 enum HomeItem { Start, Campaign, Practice, Gallery, Controls, Settings }
 readonly KeyBindingMenu settings = new KeyBindingMenu();
 OpeningCinematic opening;
 EndingCinematic endingCinematic;
 bool enteringLevel, keyboardFocus;
 Texture2D titleLogo;
 Material titleLogoMaterial;
 Texture2D[] previews, modules;
 const int Areas = 5, Rooms = 3;
 // One area start and three individual room entries on each row.
 const int Columns = Rooms + 1;
 int BackIndex => CurrentPage == Page.Campaign ? Areas * Columns : CurrentPage == Page.Practice ? Areas : 0;

 void Awake() {
  CaveChapter.Leave();
  if (ending) { endingCinematic = new EndingCinematic(); return; }
  titleLogo = Resources.Load<Texture2D>("Branding/GoatTopAdventure");
  var shader = Resources.Load<Shader>("Branding/LogoMask");
  if (titleLogo && shader) titleLogoMaterial = new Material(shader);
  if (GameStructure.ConsumeSelectionRequest()) Show(Page.Campaign);
 }

 void OnDestroy() {
  endingCinematic?.Dispose();
  opening?.Dispose();
  if (titleLogoMaterial) Destroy(titleLogoMaterial);
 }

 void StartJourney() {
  if (ending) { SceneFlow.Load(0); return; }
  MainGameProgress.StartOver();
  opening?.Dispose();
  opening = new OpeningCinematic();
 }
 void EnterLevel() {
  if (enteringLevel) return;
  enteringLevel = true;
  SceneFlow.LoadMainRoom();
 }

 void Show(Page page) {
  // Returning from a subpage puts the cursor on the button that opened it.
  Selection = page != Page.Home ? 0 : CurrentPage == Page.Campaign ? (int)HomeItem.Campaign :
   CurrentPage == Page.Practice ? (int)HomeItem.Practice : (int)HomeItem.Controls;
  CurrentPage = page;
  if (page == Page.Campaign && previews == null) {
   previews = new Texture2D[Areas * Rooms];
   for (int i = 0; i < previews.Length; i++)
    previews[i] = Resources.Load<Texture2D>("LevelPreviews/" + RoomNumber(i));
  }
  if (page == Page.Practice && modules == null)
   modules = new[] { AbilityArt.Texture(AbilityArt.ShutterCamera), AbilityArt.Texture(AbilityArt.ReplayTape),
    AbilityArt.Texture(AbilityArt.ArcaneReplayTape), AbilityArt.Texture(AbilityArt.FlashModule), AbilityArt.Texture(AbilityArt.PastLens) };
 }

 static string RoomNumber(int slot) => (slot / Rooms + 1) + "-" + (slot % Rooms + 1);

 void Activate(int item) {
  Selection = item;
  if (CurrentPage != Page.Home && item == BackIndex) { Show(Page.Home); return; }
  switch (CurrentPage) {
   case Page.Home:
    switch ((HomeItem)item) {
     case HomeItem.Start: StartJourney(); break;
     case HomeItem.Campaign: Show(Page.Campaign); break;
     case HomeItem.Practice: Show(Page.Practice); break;
     case HomeItem.Gallery: GameStructure.OpenAssets(); break;
     case HomeItem.Controls: Show(Page.Controls); break;
     case HomeItem.Settings: settings.Open(); break;
    }
    break;
   case Page.Campaign:
    int area = item / Columns, column = item % Columns;
    if (column == 0) {
     MainGameProgress.StartOver();
     GameStructure.StartArea(area + 1);
    } else GameStructure.OpenRoom(area * Rooms + column - 1);
    break;
   case Page.Practice: GameStructure.OpenAbility(item + 1); break;
  }
 }

 void Navigate(int dx, int dy) {
  keyboardFocus = true;
  if (CurrentPage == Page.Home) {
   // Two full-width campaign actions, then two pairs of smaller actions.
   if (dx != 0 && Selection >= 2) Selection ^= 1;
   if (dy > 0) Selection = Selection < 2 ? Selection + 1 : Selection < 4 ? Selection + 2 : 0;
   if (dy < 0) {
    if (Selection == 0) Selection = (int)HomeItem.Controls;
    else if (Selection >= 4) Selection -= 2;
    else Selection = Selection == 1 ? 0 : 1;
   }
   return;
  }
  int width = CurrentPage == Page.Campaign ? Columns : 1;
  if (Selection == BackIndex) {
   if (dy != 0 && BackIndex > 0) Selection = dy > 0 ? 0 : BackIndex - width;
  } else if (dy != 0) {
   int next = Selection + dy * width;
   Selection = next < 0 || next >= BackIndex ? BackIndex : next;
  } else if (dx != 0) {
   Selection = Selection / width * width + (Selection % width + dx + width) % width;
  }
 }

 void Update() {
  var k = Keyboard.current;
  bool confirm = k != null && (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame);
  bool escape = k != null && k.escapeKey.wasPressedThisFrame;
  if (ending) {
   endingCinematic.Sequence.Tick(Time.unscaledDeltaTime);
   if (escape) endingCinematic.Sequence.Skip();
   else if (endingCinematic.Sequence.Complete && confirm) StartJourney();
   return;
  }
  if (enteringLevel) return;
  if (opening != null) {
   opening.Sequence.Tick(Time.unscaledDeltaTime);
   if (escape) opening.Sequence.Skip();
   else if (confirm || (k != null && k.spaceKey.wasPressedThisFrame)) opening.Sequence.Next();
   if (opening.Sequence.Complete) EnterLevel();
   return;
  }
  if (settings.IsOpen) {
   settings.Tick();
   if (!settings.IsOpen && !keyboardFocus) Selection = 0;
   return;
  }
  if (keyboardFocus && Mouse.current != null && Mouse.current.delta.ReadValue().sqrMagnitude > 0) {
   keyboardFocus = false;
   Selection = 0;
  }
  if (k == null) return;
  if (escape && CurrentPage != Page.Home) { keyboardFocus = true; Show(Page.Home); }
  else if (k.upArrowKey.wasPressedThisFrame) Navigate(0,-1);
  else if (k.downArrowKey.wasPressedThisFrame) Navigate(0,1);
  else if (k.leftArrowKey.wasPressedThisFrame) Navigate(-1,0);
  else if (k.rightArrowKey.wasPressedThisFrame) Navigate(1,0);
  else if (confirm) { keyboardFocus = true; Activate(Selection); }
 }

 void OnGUI() {
  GUI.matrix = Matrix4x4.identity;
  var screen = new Rect(0,0,Screen.width,Screen.height);
  if (ending || opening != null || !artwork) GameUI.Panel(screen,new Color(.03f,.08f,.12f));
  else if (CurrentPage != Page.Home || settings.IsOpen) GUI.DrawTexture(screen,artwork,ScaleMode.ScaleAndCrop);
  GameUI.Begin(font);
  if (ending) {
   endingCinematic.Draw();
   if (endingCinematic.Sequence.Complete && GameUI.Button(new Rect(60,353,300,51),"再玩一次",true,"Enter")) StartJourney();
   return;
  }
  if (opening != null) {
   opening.Draw();
   if (GameUI.Button(new Rect(726,30,194,36),"略過劇情",false,"Esc")) EnterLevel();
   return;
  }
  if (settings.IsOpen) { settings.Draw(); return; }
  // Delay navigation until all controls on the current page have been drawn.
  int clicked = -1;
  bool en = GameLanguage.English;
  int focus = keyboardFocus ? Selection : -1;
  switch (CurrentPage) {
   case Page.Home:
    clicked = TitleMenu.Home(artwork,titleLogo,titleLogoMaterial,en,focus);
    break;
   case Page.Campaign:
    clicked = TitleMenu.Campaign(previews,en,focus);
    break;
   case Page.Practice:
    clicked = TitleMenu.Practice(modules,en,focus);
    break;
   case Page.Controls:
    TitleMenu.Controls(en);
    break;
  }
  if (CurrentPage != Page.Home && TitleMenu.Back(focus,BackIndex)) clicked = BackIndex;
  if (clicked >= 0) {
   keyboardFocus = false;
   Activate(clicked);
   Selection = 0;
  }
 }
}
}
