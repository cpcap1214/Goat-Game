using UnityEngine;
using UnityEngine.SceneManagement;

namespace OneMoreTime {
public sealed class CampaignMusic : MonoBehaviour {
 static CampaignMusic current;
 AudioSource source;

 internal static string Track(string scene) {
  int slot = GameStructure.Slot(scene);
  if (slot < 0) return null;
  switch (slot / 3) {
   case 0: return "Acorn Aperture";
   case 1: return "Cascade in Focus";
   case 3: return "The Clockwork Gallery";
   case 4: return "Petals Under Snow";
   default: return null; // CaveEffects owns the cavern score and pause mix.
  }
 }

 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
 static void Register() {
  SceneManager.activeSceneChanged -= OnSceneChanged;
  SceneManager.activeSceneChanged += OnSceneChanged;
 }

 static void OnSceneChanged(Scene previous, Scene next) {
  string track = Track(next.name);
  if (current && current.source.clip.name == track) return;
  if (current) {
   current.source.Stop();
   Destroy(current.gameObject);
   current = null;
  }
  if (track == null) return;
  var clip = Resources.Load<AudioClip>("CampaignMusic/" + track);
  if (!clip) {
   Debug.LogError("Missing campaign music: " + track);
   return;
  }
  var player = new GameObject("Campaign Music");
  DontDestroyOnLoad(player);
  current = player.AddComponent<CampaignMusic>();
  var music = current.source = player.AddComponent<AudioSource>();
  music.clip = clip;
  music.loop = true;
  music.volume = GameAudio.MusicVolume;
  music.Play();
 }

 void Update() { source.volume = GameAudio.MusicVolume; }
}
}
