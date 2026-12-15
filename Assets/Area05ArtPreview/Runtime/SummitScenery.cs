using UnityEngine;
using OneMoreTime;

namespace Area05ArtPreview {
// The ending has a fixed era and its own camera. Leave both to SakuraSummitEnding.
public sealed class SummitScenery : MonoBehaviour {
 Strata strata;
 SurfaceMix surfaces;
 void Start(){
  strata=new Strata(transform);
  strata.Show(true);
  surfaces=new SurfaceMix(transform);
  surfaces.Show(true);
  var terrain=transform.Find("Summit terrain");
  if(!terrain)return;
  var wall=terrain.Find("J left wall/Monochrome block");
  if(wall&&wall.TryGetComponent<SpriteRenderer>(out var block)){
   var b=block.bounds;
   strata.PlaceRock(terrain,"Landing cliff",new Rect(b.min,b.size),1,block.sortingOrder);
   block.forceRenderingOff=true;
  }
  var palette=SceneryPalette.Load();
  var tree=transform.Find("Permanent past terrain/Giant sakura tree/Low-poly sakura tree");
  if(!tree||!palette||!palette.cherry)return;
  SceneryPalette.Place(terrain,"Summit cherry",palette.cherry,new Rect(7,2,22,22),-2);
  foreach(var r in tree.GetComponentsInChildren<Renderer>(true))r.forceRenderingOff=true;
  foreach(var r in terrain.GetComponentsInChildren<MeshRenderer>())
   if(r.name.StartsWith("Summit sakura canopy"))r.forceRenderingOff=true;
 }
 void OnDestroy(){
  surfaces?.Dispose();
  strata?.Dispose();
 }
}
}
