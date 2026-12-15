using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace OneMoreTime.Tests {
public class JournalAndFilterTests {
 [UnityTest] public IEnumerator DamIsSceneryAndOnlyThePastFramesTheWholeSpan(){
  GameStructure.OpenRoom(13);
  yield return null;
  var room=Object.FindAnyObjectByType<ChapterOneRoom>();
  room.AutoTick=false;
  var camera=room.room.view;
  var dam=room.landscape.dam;
  var deck=room.eraGroups.Single(x=>x.name=="Ancient stone dam");
  room.room.player.ResetAt(new Vector2(48,6));
  Assert.IsTrue(room.TrySwitchEra());
  Assert.IsFalse(deck.GetComponent<BoxCollider2D>().enabled);
  Assert.IsEmpty(dam.counter.text);
  Assert.IsTrue(dam.panelCounters.All(x=>string.IsNullOrEmpty(x.text)));
  yield return new WaitForSecondsRealtime(.55f);
  float half=camera.orthographicSize*camera.aspect;
  Assert.Less(camera.transform.position.x-half,47.6f);
  Assert.That(camera.transform.position.x+half,Is.EqualTo(72).Within(.02f));
  Assert.IsTrue(room.TrySwitchEra());
  yield return new WaitForSecondsRealtime(.55f);
  Assert.That(camera.orthographicSize*camera.aspect,Is.EqualTo(10).Within(.02f));
  Assert.IsTrue(room.landscape.dam.presentIce.Any(x=>x.activeSelf));
 }
 [UnityTest] public IEnumerator GlimmerHasSnowAndJournalOpensOnlyOnce(){
  GameStructure.OpenRoom(12);
  yield return null;
  var room=Object.FindAnyObjectByType<ChapterOneRoom>();
  var mound=GameObject.Find("Snow mound hiding the lens").GetComponent<SpriteRenderer>();
  Assert.AreEqual("SnowNestedMounds",mound.sprite.name);
  Assert.IsFalse(mound.forceRenderingOff);
  Assert.IsTrue(mound.bounds.Contains(room.landscape.glimmer.position));
  var journal=room.replay.Controls.Pause;
  journal.QueueLesson(4);
  Assert.IsTrue(journal.BeginLesson(room.replay));
  Assert.AreEqual(4,journal.Selected);
  Assert.IsFalse(journal.BeginLesson(room.replay));
 }
 [UnityTest] public IEnumerator ShuttlesApproachTheirSwitchBeforeCarryingThePlayer(){
  GameStructure.OpenRoom(14);
  yield return null;
  var room=Object.FindAnyObjectByType<ChapterOneRoom>();
  room.AutoTick=false;
  int count=0;
  foreach(var deck in room.replay.platforms.Where(x=>x.plate&&x.cycleSeconds>0)){
   deck.ResetState();
   deck.plate.RestoreRewind(1);
   Vector3 offset=deck.plate.transform.position-deck.transform.position;
   deck.Tick(.02f);
   Assert.Greater(Vector2.Dot(offset,deck.Delta),0,deck.name);
   count++;
  }
  Assert.AreEqual(2,count);
 }
}
}
