using Unity.Mathematics;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.OutZones
{
	public class OutZonesRendererFeature : ScriptableRendererFeature
	{
		private static readonly int _playerPositionWsId;

		private OutZonesVolumeComponent _volumeComponent;

		private OutZonesRenderPass _outZonesRenderPass;

		public override void Create()
		{
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}

		private float2 GetObserverXZ()
		{
			return default(float2);
		}
	}
}
