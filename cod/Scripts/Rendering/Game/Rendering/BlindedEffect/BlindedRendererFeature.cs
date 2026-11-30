using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.BlindedEffect
{
	public class BlindedRendererFeature : ScriptableRendererFeature, ISerializationCallbackReceiver
	{
		[SerializeField]
		public BlindingSettings _settings;

		private BlindedPass _pass;

		private Material _blindingMaterial;

		public override void Create()
		{
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}

		private bool ShouldDrawEffect([In][IsReadOnly] ref RenderingData renderingData)
		{
			return false;
		}

		private bool ValidateParameters(float blindedOpacity)
		{
			return false;
		}

		protected override void Dispose(bool disposing)
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
