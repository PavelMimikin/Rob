using UnityEngine;
using Utils.BakedLighting.Lightmaps.Data;

namespace Utils.BakedLighting.Lightmaps
{
	[ExecuteInEditMode]
	public class SceneLightmapDataApplier : MonoBehaviour
	{
		public LightmappedRenderersData LightmappedRenderersData;

		public MixedLightsData MixedLightsData;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
