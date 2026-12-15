using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace OneMoreTime.Tests
{
    public class CampaignArtTests
    {
        [UnityTest]
        public IEnumerator CampaignUsesOneVisualLayerWithoutStartingPreview()
        {
            MainGameProgress.StartOver();
            MainGameProgress.RecordDeath();
            GameStructure.StartArea(1);
            for (int slot = 0; slot < GameStructure.RoomScenes.Length; slot++)
            {
                yield return null;
                yield return null;
                string scene = GameStructure.RoomScenes[slot];
                Assert.AreEqual(scene, SceneManager.GetActiveScene().name);
                CheckArtwork();
                var scripts = Object.FindObjectsByType<MonoBehaviour>(
                    FindObjectsInactive.Include, FindObjectsSortMode.None);
                Assert.IsFalse(scripts.Any(x => x && x.GetType().Name == "PreviewTour"), scene);
                var layers = scripts.Where(x => x && x.GetType().Name == "PreviewRoomStyle").ToArray();
                Assert.AreEqual(1, layers.Length, scene);
                var layer = layers[0];
                Assert.AreEqual("Area0" + (slot / 3 + 1) + "ArtPreview", layer.GetType().Namespace);
                var overlay = (GameObject)layer.GetType().GetProperty("Overlay").GetValue(layer);
                Assert.IsTrue(overlay.activeInHierarchy, scene);
                Assert.IsEmpty(overlay.GetComponentsInChildren<Collider2D>(true), scene);
                Assert.IsTrue(MainGameProgress.IsMainJourney);
                Assert.AreEqual(1, MainGameProgress.DeathCount);
                Assert.AreEqual(1f, Time.timeScale);
                if (scene == "Main_Room06")
                {
                    var island = layer.transform.Find("Route and mechanisms/Plate grass island");
                    var deck = island.GetComponent<Collider2D>().bounds;
                    var bank = overlay.transform.Find("Plate island sandstone");
                    var tiles = bank.GetComponentsInChildren<SpriteRenderer>();
                    Assert.AreEqual(deck.max.y, tiles.Max(r => r.bounds.max.y), .01f);
                    Assert.AreEqual(deck.min.x, tiles.Min(r => r.bounds.min.x), .01f);
                    Assert.AreEqual(deck.max.x, tiles.Max(r => r.bounds.max.x), .01f);
                }
                if (scene == "Main_Room08")
                {
                    var curtain = layer.GetComponentsInChildren<WaterFeature>()
                        .Single(w => w.name == "Grand Waterfall — foreground curtain");
                    var face = curtain.GetComponent<SpriteRenderer>();
                    Assert.IsTrue(face.enabled && !face.forceRenderingOff, "The exit waterfall is hidden");
                }
                if (slot == 6)
                {
                    var cave = layer.GetComponent<CaveRoom>();
                    cave.SetPaused(true);
                    cave.SetPaused(false);
                    cave.Respawn();
                    yield return null;
                    Assert.IsTrue(overlay.activeInHierarchy && !cave.Paused);
                }
                if (slot + 1 < GameStructure.RoomScenes.Length)
                    Assert.IsTrue(GameStructure.Advance(scene));
            }
            SceneManager.LoadScene("Area05_SummitEnding");
            yield return null;
            CheckArtwork();
            Assert.IsFalse(Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
                .Any(x => x && x.GetType().Name == "PreviewRoomStyle"));
        }

        static void CheckArtwork()
        {
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            foreach (var renderer in root.GetComponentsInChildren<Renderer>())
            {
                if (!renderer.enabled || renderer.forceRenderingOff) continue;
                Assert.IsTrue(renderer.sharedMaterial && renderer.sharedMaterial.shader &&
                    renderer.sharedMaterial.shader.name != "Hidden/InternalErrorShader", renderer.name);
                if (renderer is SpriteRenderer sprite) Assert.IsTrue(sprite.sprite, renderer.name);
                if (renderer.TryGetComponent<MeshFilter>(out var filter))
                    Assert.IsTrue(filter.sharedMesh, renderer.name);
            }
        }

        [TearDown]
        public void ClearJourney() => MainGameProgress.ReturnToMenu();
    }
}
