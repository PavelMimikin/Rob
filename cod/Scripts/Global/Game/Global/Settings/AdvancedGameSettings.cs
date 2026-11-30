using System.Collections.Generic;
using UnityEngine;
using Utils.RenderersCullingSystem;

namespace Game.Global.Settings
{
	[CreateAssetMenu(fileName = "AdvancedGameSettings", menuName = "ScriptableObjects/Settings/AdvancedGameSettings")]
	public class AdvancedGameSettings : ScriptableObject
	{
		[field: SerializeField]
		public RenderersCullingCommonSettings RenderersCullingCommonSettings { get; private set; }

		[field: SerializeField]
		public List<RenderersCullingPreset> OrdinaryObjectsCullingPresets { get; private set; }

		[field: SerializeField]
		public List<RenderersCullingPreset> HidingObjectCullingPresets { get; private set; }

		[field: SerializeField]
		public WaterQualityPresetViewDescriptions WaterQualityPresetViewDescriptions { get; private set; }

		[field: SerializeField]
		public ShadowQualityPresetViewDescriptions ShadowQualityPresetViewDescriptions { get; private set; }

		[field: SerializeField]
		public GrassQualityPresetViewDescriptions GrassQualityPresetViewDescriptions { get; private set; }

		[field: SerializeField]
		public RenderersCullingPresetViewDescriptions OrdinaryCullingViewDescriptions { get; private set; }

		[field: SerializeField]
		public RenderersCullingPresetViewDescriptions HidingObjectCullingViewDescriptions { get; private set; }
	}
}
