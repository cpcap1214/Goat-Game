using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace OneMoreTime.Tests {
public class PhotoContestTests {
 [TearDown] public void Reset(){MainGameProgress.ReturnToMenu();}

 [UnityTest] public IEnumerator ShutterArchivesTheWorldAndSummitBypassesCooldown(){
  GameStructure.OpenRoom(2);
  yield return null;
  yield return null;
  var room=Object.FindAnyObjectByType<MainRoom>();
  var album=PhotoRoll.Current;
  Assert.IsTrue(room.shutter.Press());
  Assert.IsFalse(room.shutter.Press());
  Assert.AreEqual(1,album.Pictures.Count);
  Assert.IsFalse(album.Capture(room.view));
  Assert.AreEqual(2,album.Pictures[0].slot);
  Assert.IsTrue(File.Exists(Path.Combine(album.Folder,"0001.jpg")));
  SceneManager.LoadScene("Area05_SummitEnding");
  yield return null;
  yield return null;
  var ending=Object.FindAnyObjectByType<SakuraSummitEnding>();
  Assert.AreSame(album,PhotoRoll.Current);
  Assert.IsTrue(album.Capture(ending.view,true));
  Assert.AreEqual(2,album.Pictures.Count);
  Assert.IsTrue(album.Pictures.Last().summit);
  Assert.IsFalse(album.Submit(2));
  Assert.IsTrue(album.Submit(0));
  Assert.IsFalse(album.Submit(1));
  CollectionAssert.AreEqual(album.Pictures[0].jpeg,File.ReadAllBytes(Path.Combine(album.Folder,"Winner.jpg")));
  MainGameProgress.StartOver();
  Assert.IsEmpty(PhotoRoll.Current.Pictures);
 }
 [UnityTest] public IEnumerator SummitShutterThenLeftAndEnterAwardsTheEarlierPhoto(){
  MainGameProgress.StartOver();
  SceneManager.LoadScene("Area05_SummitEnding");
  yield return null;
  yield return null;
  var ending=Object.FindAnyObjectByType<SakuraSummitEnding>();
  var album=PhotoRoll.Current;
  Assert.IsTrue(album.Capture(ending.view));
  var fixture=new InputTestFixture();
  fixture.Setup();
  InputSystem.settings.SetInternalFeatureFlag("USE_READ_VALUE_CACHING",false);
  KeyBindings.Reload();
  var keyboard=InputSystem.AddDevice<Keyboard>();
  void Press(params Key[] keys){
   InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
   InputSystem.Update();
   foreach(var key in keys)Assert.IsTrue(keyboard[key].wasPressedThisFrame,key.ToString());
   ending.SendMessage("Update");
  }
  try{
   keyboard.MakeCurrent();
   // Begin above the tree after the two player-controlled steps.
   ending.player.ResetAt(new Vector2(ending.treeTriggerX+.2f,3));
   Time.timeScale=5;
   float deadline=Time.realtimeSinceStartup+15;
   while(ending.Current!=SakuraSummitEnding.Stage.Photograph&&Time.realtimeSinceStartup<deadline)yield return null;
   Assert.AreEqual(SakuraSummitEnding.Stage.Photograph,ending.Current);
   yield return new WaitForSeconds(1.7f);
   Press();
   Press(KeyBindings.Get(GameAction.Shutter));
   Assert.AreEqual(SakuraSummitEnding.Stage.Flash,ending.Current);
   Press();
   yield return new WaitForSeconds(1.5f);
   Time.timeScale=1;
   yield return new WaitForSecondsRealtime(.4f);
   Assert.AreEqual(SakuraSummitEnding.Stage.Ended,ending.Current);
   Assert.AreEqual(2,album.Pictures.Count);
   Assert.IsTrue(album.Pictures[1].summit);
   Press(Key.LeftArrow);
   Press(Key.Enter);
   Assert.AreSame(album.Pictures[0],album.Winner);
  }finally{
   InputSystem.RemoveDevice(keyboard);
   fixture.TearDown();
   KeyBindings.Reload();
   Time.timeScale=1;
  }
 }
 [UnityTest] public IEnumerator ShortlistIsBoundedAndKeepsFinalEvenAfterAnOrdinaryExposure(){
  SceneManager.LoadScene("Area05_SummitEnding");
  yield return null;
  yield return null;
  var camera=Object.FindAnyObjectByType<SakuraSummitEnding>().view;
  var album=new PhotoRoll(0);
  for(int i=0;i<10;i++){
   camera.transform.position+=Vector3.right;
   Assert.IsTrue(album.Capture(camera));
  }
  Assert.IsFalse(album.Submit(0));
  Assert.IsTrue(album.Capture(camera,true));
  Assert.AreEqual(8,album.Pictures.Count);
  Assert.AreEqual(8,album.Pictures.Select(p=>p.number).Distinct().Count());
  Assert.AreEqual(11,album.Pictures.Last().number);
  Assert.IsTrue(album.Pictures.Last().summit);
  var image=new Texture2D(2,2);
  Assert.IsTrue(image.LoadImage(album.Pictures.Last().jpeg));
  Assert.AreEqual(960,image.width);
  Assert.AreEqual(540,image.height);
  Assert.IsTrue(image.GetPixels32().Distinct().Take(20).Count()==20);
  Object.Destroy(image);
  Assert.IsTrue(album.Submit(7));
  Assert.IsTrue(album.Winner.summit);
 }
}
}
