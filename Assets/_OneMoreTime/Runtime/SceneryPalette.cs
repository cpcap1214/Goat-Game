using UnityEngine;

namespace OneMoreTime {
// Direct references keep these details independent of the active room's sprite names.
public sealed class SceneryPalette : ScriptableObject {
 public Sprite cavern, rock, ceiling, crystal, pool, cherry;
 public static SceneryPalette Load() => Resources.Load<SceneryPalette>("CampaignArt/SceneryPalette");

 // Match the visible rectangle even for sprites imported with a bottom-left pivot.
 public static SpriteRenderer Place(Transform parent, string name, Sprite sprite, Rect rect, int order) {
  var r = new GameObject(name).AddComponent<SpriteRenderer>();
  r.transform.SetParent(parent, false);
  r.sprite = sprite;
  r.sortingOrder = order;
  var size = sprite.bounds.size;
  r.transform.localScale = new Vector3(rect.width / size.x, rect.height / size.y, 1);
  r.transform.position = (Vector3)rect.center - r.transform.TransformVector(sprite.bounds.center);
  return r;
 }
}
}
