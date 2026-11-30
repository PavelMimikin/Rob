using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.WaterEffects
{
	public class WaterEffectsFeature : ScriptableRendererFeature
	{
		private const float _maxReceiverDistance = 50f;

		public WaterEffectsSettings Settings;

		private WaterEffectsSimulationPass _waterEffectsSimulationPass;

		private readonly HashSet<WaterEffectsReceiver> _waterEffectsReceivers;

		private bool _isSupported;

		public static WaterEffectsFeature Instance { get; private set; }

		public bool HasReceivers
		{
			get
			{
				return false;
			}
		}

		public override void Create()
		{
		}

		public void RegisterReceiver(WaterEffectsReceiver waterEffectsReceiver)
		{
		}

		public void UnregisterReceiver(WaterEffectsReceiver waterEffectsReceiver)
		{
		}

		public void SetEffectsEnabledIfSupported(bool enabled)
		{
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}

		private WaterEffectsReceiver FindClosestReceiver(Vector3 cameraPositionWS)
		{
			return null;
		}

		private static void DisableSimulation()
		{
		}

		protected override void Dispose(bool disposing)
		{
		}

		private void ReleaseSimulationPass()
		{
		}
	}
}
