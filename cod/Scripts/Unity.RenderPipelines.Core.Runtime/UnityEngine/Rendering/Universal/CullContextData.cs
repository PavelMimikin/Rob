using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering.Universal
{
	public class CullContextData : ContextItem
	{
		internal ScriptableRenderContext? m_RenderContext;

		public override void Reset()
		{
		}

		public void SetRenderContext([In][IsReadOnly] ref ScriptableRenderContext renderContext)
		{
		}

		public CullingResults Cull(ref ScriptableCullingParameters parameters)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(CullingResults);
		}

		public void CullShadowCasters(CullingResults cullingResults, ShadowCastersCullingInfos shadowCastersCullingInfos)
		{
		}
	}
}
