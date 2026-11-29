using System;

namespace UnityEngine.Rendering.Universal;

public class CullContextData : ContextItem
{
	internal Nullable m_RenderContext;

	public override void Reset()
	{
	}

	public void SetRenderContext(in ScriptableRenderContext renderContext)
	{
	}

	public CullingResults Cull(ref ScriptableCullingParameters parameters)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public void CullShadowCasters(CullingResults cullingResults, ShadowCastersCullingInfos shadowCastersCullingInfos)
	{
	}
}
