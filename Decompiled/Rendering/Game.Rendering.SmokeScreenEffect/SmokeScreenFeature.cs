using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.SmokeScreenEffect;

public class SmokeScreenFeature : ScriptableRendererFeature, ISerializationCallbackReceiver
{
	[SerializeField]
	private SmokeScreenSettings _settings;

	private Material _smokeScreenMaterial;

	private SmokeScreenPass _smokeScreenPass;

	public override void Create()
	{
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
	}

	private bool ShouldDrawEffect(in RenderingData renderingData)
	{
		return false;
	}

	private bool ValidateParameters(float smokeAlpha)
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
