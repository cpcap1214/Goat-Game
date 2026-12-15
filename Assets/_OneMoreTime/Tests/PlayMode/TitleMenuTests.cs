using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace OneMoreTime.Tests {
public class TitleMenuTests : InputTestFixture {
 Keyboard keyboard;
 MenuScreen menu;
 [SetUp] public override void Setup() {
  base.Setup();
  InputSystem.settings.SetInternalFeatureFlag("USE_READ_VALUE_CACHING",false);
  keyboard=InputSystem.AddDevice<Keyboard>();
  keyboard.MakeCurrent();
  KeyBindings.Reload();
 }
 [TearDown] public override void TearDown() {
  base.TearDown();
  KeyBindings.Reload();
  MainGameProgress.ReturnToMenu();
 }
 IEnumerator Home() {
  SceneFlow.Load(0);
  yield return null;
  menu=Object.FindAnyObjectByType<MenuScreen>();
  Assert.AreEqual(MenuScreen.Page.Home,menu.CurrentPage);
  Assert.AreEqual(0,menu.Selection);
 }
 void Tap(Key key) {
  InputSystem.QueueStateEvent(keyboard,new KeyboardState(key));
  InputSystem.Update();
  menu.SendMessage("Update");
  InputSystem.QueueStateEvent(keyboard,new KeyboardState());
  InputSystem.Update();
 }
 [UnityTest] public IEnumerator DefaultActionStartsStoryThenForest() {
  yield return Home();
  Tap(Key.Enter);
  Assert.IsTrue(MainGameProgress.IsMainJourney);
  Assert.AreEqual("MainMenu",SceneManager.GetActiveScene().name);
  Tap(Key.Escape);
  yield return null;
  Assert.AreEqual(GameStructure.RoomScenes[0],SceneManager.GetActiveScene().name);
 }
 [UnityTest] public IEnumerator CampaignStartsAnAreaOrEntersARoomDirectly() {
  yield return Home();
  Tap(Key.DownArrow);
  Tap(Key.Enter);
  Assert.AreEqual(MenuScreen.Page.Campaign,menu.CurrentPage);
  Tap(Key.DownArrow);
  Tap(Key.Enter);
  yield return null;
  Assert.IsTrue(MainGameProgress.IsMainJourney);
  Assert.AreEqual(GameStructure.RoomScenes[3],SceneManager.GetActiveScene().name);
  GameStructure.OpenSelection();
  yield return null;
  menu=Object.FindAnyObjectByType<MenuScreen>();
  Assert.AreEqual(MenuScreen.Page.Campaign,menu.CurrentPage);
  Tap(Key.DownArrow);
  Tap(Key.RightArrow);
  Tap(Key.RightArrow);
  Tap(Key.Enter);
  yield return null;
  Assert.AreEqual(GameStructure.RoomScenes[4],SceneManager.GetActiveScene().name);
  Assert.IsTrue(MainGameProgress.IsDebugMode);
 }
 [UnityTest] public IEnumerator PracticeAndControlsReturnToTheirOwnButtons() {
  yield return Home();
  Tap(Key.DownArrow);
  Tap(Key.DownArrow);
  Tap(Key.Enter);
  Assert.AreEqual(MenuScreen.Page.Practice,menu.CurrentPage);
  Tap(Key.Escape);
  Assert.AreEqual(2,menu.Selection);
  Tap(Key.DownArrow);
  Tap(Key.Enter);
  Assert.AreEqual(MenuScreen.Page.Controls,menu.CurrentPage);
  Tap(Key.Escape);
  Assert.AreEqual(4,menu.Selection);
  Tap(Key.UpArrow);
  Tap(Key.Enter);
  Tap(Key.DownArrow);
  Tap(Key.Enter);
  yield return null;
  Assert.AreEqual("Debug_Ability2",SceneManager.GetActiveScene().name);
 }
 [Test] public void EachRoomHasALandscapePreview() {
  for(int i=0;i<GameStructure.RoomScenes.Length;i++){
   string name=(i/3+1)+"-"+(i%3+1);
   var image=Resources.Load<Texture2D>("LevelPreviews/"+name);
   Assert.IsNotNull(image,name);
   Assert.AreEqual(320,image.width,name);
   Assert.AreEqual(180,image.height,name);
  }
 }
}
}
