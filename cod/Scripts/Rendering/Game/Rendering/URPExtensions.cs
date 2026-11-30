using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering
{
	public static class URPExtensions
	{
		private const string _renderDataListFieldName = "m_RendererDataList";

		private static readonly Dictionary<string, FieldInfo> _cachedFieldInfo;

		private static readonly Dictionary<ValueTuple<UniversalRenderPipelineAsset, string, Type>, object> _cachedFeatures;

		private static UniversalRenderPipelineAsset UrpAsset
		{
			get
			{
				return null;
			}
		}

		[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
		private static void ResetCachedFieldInfos()
		{
		}

		public static RTHandle GetRendererTexture(this ScriptableRenderer renderer, string name)
		{
			return null;
		}

		public static void ForceReleaseRenderTargets(this ScriptableRenderer renderer)
		{
		}

		public static RenderingMode GetRenderingMode(this ScriptableRenderer renderer)
		{
			return RenderingMode.Forward;
		}

		public static Material GetRendererMaterial(this ScriptableRenderer renderer, string name)
		{
			return null;
		}

		public static List<ScriptableRendererFeature> GetRendererFeature(this UniversalRenderPipelineAsset asset, string name)
		{
			return null;
		}

		public static List<ScriptableRendererFeature> GetRendererFeature(string name)
		{
			return null;
		}

		public static List<T> GetRendererFeature<T>(this UniversalRenderPipelineAsset asset, string name) where T : ScriptableRendererFeature
		{
			return null;
		}

		public static void InstantiateAllRenderers(this RenderPipelineAsset asset)
		{
		}

		private static void SetScriptableRendererDataFeatures(ScriptableRendererData scriptableRendererData, List<ScriptableRendererFeature> features)
		{
		}

		public static void SetActive(this List<ScriptableRendererFeature> features, bool value)
		{
		}

		public static bool IsActive(this List<ScriptableRendererFeature> features)
		{
			return false;
		}

		public static void Enable(this List<ScriptableRendererFeature> features, bool value)
		{
		}

		public static bool IsExcludedCameraType(this ScriptableRendererFeature scriptableRendererFeature, CameraType cameraType, CameraType excludedCameraTypes = (CameraType)20)
		{
			return false;
		}

		public static void SetAdditionalLightsRenderingMode(this UniversalRenderPipelineAsset asset, LightRenderingMode mode)
		{
		}

		public static LightRenderingMode GetAdditionalLightsRenderingMode(this UniversalRenderPipelineAsset asset)
		{
			return LightRenderingMode.Disabled;
		}

		public static void SetAdditionalLightsShadows(this UniversalRenderPipelineAsset asset, bool enable)
		{
		}

		public static bool GetAdditionalLightsShadows(this UniversalRenderPipelineAsset asset)
		{
			return false;
		}

		public static void SetMainLightShadows(this UniversalRenderPipelineAsset asset, bool enable)
		{
		}

		public static void SetShadowsResolution(this UniversalRenderPipelineAsset asset, int resolution)
		{
		}

		public static void SetCascadeSplit2(this UniversalRenderPipelineAsset asset, float cascadeSplit)
		{
		}

		public static void SetCascadeSplit3(this UniversalRenderPipelineAsset asset, Vector2 cascadeSplit)
		{
		}

		public static void SetCascadeSplit4(this UniversalRenderPipelineAsset asset, Vector3 cascadeSplit)
		{
		}

		public static bool GetMainLightShadows(this UniversalRenderPipelineAsset asset)
		{
			return false;
		}

		public static int GetShadowsResolution(this UniversalRenderPipelineAsset asset)
		{
			return 0;
		}

		public static float GetCascadeSplit2(this UniversalRenderPipelineAsset asset)
		{
			return 0f;
		}

		public static Vector2 GetCascadeSplit3(this UniversalRenderPipelineAsset asset)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static Vector3 GetCascadeSplit4(this UniversalRenderPipelineAsset asset)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static void ApplyShadowsQualityPreset(this UniversalRenderPipelineAsset asset, ShadowsQualityPreset preset)
		{
		}

		public static ShadowsQualityPreset GetShadowsQualityPreset(this UniversalRenderPipelineAsset asset)
		{
			return null;
		}

		private static T GetPrivateField<T>(UniversalRenderPipelineAsset asset, string fieldName)
		{
			return default(T);
		}

		private static void SetPrivateField<T>(UniversalRenderPipelineAsset asset, string fieldName, T value)
		{
		}
	}
}
