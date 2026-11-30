using System;
using System.Collections.Generic;
using ShinySSRR;
using UnityEngine;
using Utils.ShinySSRR.Runtime.Extension.AdditionalProperties;

namespace Utils.ShinySSRR.Runtime.Extension
{
	[Serializable]
	public class ReflectionsExtension
	{
		private const string EnableDoubleRenderers = "ENABLE_DOUBLE_RENDERERS_REFLECTION";

		private const string EnableMetallicFromSmoothnessTexture = "ENABLE_METALLIC_FROM_SMOOTHNESS_TEXTURE";

		private static readonly int SmoothnessChannelMaskProperty;

		private static readonly int MetallicChannelMaskProperty;

		[Tooltip("Enabled for horizontal surfaces where car can ride, so its reflection is created using double geometry.")]
		public bool DoubleRenderersReflectionEnabled;

		[Tooltip("Set 1 to the channel where combined texture contains smoothness data.")]
		public Vector4 SmoothnessChannelMask;

		[Tooltip("Enable when metallic and smoothness are in the same texture instead of single metallic value.")]
		public bool MetallicFromSmoothnessMap;

		[Tooltip("Set 1 to the channel where combined texture contains metallic data.")]
		public Vector4 MetallicChannelMask;

		public List<Renderer> ListOfRenderers;

		public List<ReflectionMaterialProperty> AdditionalReflectionMaterialProperties;

		public List<ReflectionMaterialKeyword> AdditionalReflectionMaterialKeywords;

		public void UpdateMaterial(Material originalMaterial, Material reflectionMaterial)
		{
		}

		public void RefreshListRenderers(Reflections reflections, List<Renderer> resultRenderers)
		{
		}
	}
}
