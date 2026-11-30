using Unity.Collections;

namespace UnityEngine.Rendering.Universal
{
	internal static class ShadowCulling
	{
		private static readonly ProfilingSampler computeShadowCasterCullingInfosMarker;

		public static NativeArray<URPLightShadowCullingInfos> CullShadowCasters(ref ScriptableRenderContext context, UniversalShadowData shadowData, ref AdditionalLightsShadowAtlasLayout shadowAtlasLayout, ref CullingResults cullResults)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(NativeArray<URPLightShadowCullingInfos>);
		}

		private static void ComputeShadowCasterCullingInfos(UniversalShadowData shadowData, ref AdditionalLightsShadowAtlasLayout shadowAtlasLayout, ref CullingResults cullingResults, out ShadowCastersCullingInfos shadowCullingInfos, out NativeArray<URPLightShadowCullingInfos> urpVisibleLightsShadowCullingInfos)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			shadowCullingInfos = default(ShadowCastersCullingInfos);
			urpVisibleLightsShadowCullingInfos = default(NativeArray<URPLightShadowCullingInfos>);
		}

		private static BatchCullingProjectionType GetCullingProjectionType(LightType type)
		{
			return (BatchCullingProjectionType)0;
		}
	}
}
