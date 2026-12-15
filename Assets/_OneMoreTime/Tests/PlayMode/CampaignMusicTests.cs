#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace OneMoreTime.Tests {
public class CampaignMusicTests {
 [UnityTest] public IEnumerator OneLoopPerArea() {
  string[] tracks = {"Acorn Aperture", "Cascade in Focus", null, "The Clockwork Gallery", "Petals Under Snow"};
  AudioSource previous = null;
  int slot = 0;
  foreach (string scene in GameStructure.RoomScenes.Concat(new[]{"Area05_SummitEnding","MainMenu"})) {
   MainGameProgress.BeginDebug();
   CaveChapter.Leave();
   EditorSceneManager.LoadSceneInPlayMode(GameStructure.ScenePath(scene),new LoadSceneParameters(LoadSceneMode.Single));
   yield return null;
   yield return null;
   var player = Object.FindAnyObjectByType<CampaignMusic>();
   var expected = slot < 15 ? tracks[slot / 3] : null;
   if (expected == null) {
    Assert.IsFalse(player,scene);
   } else {
    Assert.IsTrue(player,scene);
    var loops = Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Where(s=>s.loop && s.clip).ToArray();
    Assert.AreEqual(1,loops.Length,scene);
    var music = loops[0];
    Assert.AreEqual(expected,music.clip.name,scene);
    Assert.AreEqual(GameAudio.MusicVolume,music.volume,.001f);
    Assert.Greater(music.clip.length,120);
    Assert.AreEqual(AudioClipLoadType.CompressedInMemory,music.clip.loadType);
    float deadline = Time.realtimeSinceStartup + 4;
    while (music.timeSamples == 0 && Time.realtimeSinceStartup < deadline) yield return null;
    Assert.IsTrue(music.isPlaying,scene);
    Assert.Greater(music.timeSamples,0,scene);
    if (slot % 3 != 0) Assert.AreSame(previous,music,scene);
    previous = music;
   }
   slot++;
  }
 }
}
}
#endif
