using System;
using System.Collections.Generic;
using UnityEngine;
using Utils.ShinySSRR.Runtime.Extension;

namespace ShinySSRR
{
	[ExecuteInEditMode]
	public class Reflections : MonoBehaviour
	{
		public class SSR_Renderer
		{
			public Renderer renderer;

			public Material[] ssrMaterials;

			public readonly List<Material> originalMaterials;

			private readonly List<Material> tempMaterials;

			public bool isInitialized;

			public bool exclude;

			public Collider collider;

			public bool hasStaticBounds;

			public Bounds staticBounds;

			public void Init(Material ssrMat)
			{
			}

			public void DestroyMaterials()
			{
			}

			public void CheckMaterialChanges(Material shinyMat)
			{
			}

			public void UpdateMaterialProperties()
			{
			}

			public void UpdateMaterialProperties(Reflections go, ShinyScreenSpaceRaytracedReflections globalSettings)
			{
			}
		}

		[Tooltip("Prevent this object from receiving reflections")]
		public bool ignore;

		[Tooltip("On which objects should reflections apply")]
		public Scope scope;

		[Tooltip("Include only objects matching this layer mask")]
		public LayerMask layerMask;

		[Tooltip("Include only objects including this text")]
		public string nameFilter;

		[Tooltip("Optionally specify which submeshes can receive reflections. Set this to 0 to apply reflections to all submeshes.")]
		public int subMeshMask;

		[Header("Material Features")]
		[Tooltip("Source for the smoothness map")]
		public SmoothnessSource smoothnessSource;

		public Texture customSmoothnessMap;

		[Tooltip("Custom material property name for the smoothness map")]
		public string materialSmoothnessMapPropertyName;

		[Tooltip("Custom material property name for the metallic intensity")]
		public string materialReflectivityPropertyName;

		[Tooltip("Custom material property name for the smoothness intensity")]
		public string materialSmoothnessIntensityPropertyName;

		[Tooltip("Smoothness value used if material has no smoothness property.")]
		[Range(0f, 1f)]
		public float smoothness;

		[Tooltip("Metallic value used if material has no metallic property.")]
		[Range(0f, 1f)]
		public float metallic;

		[Tooltip("Apply a different smoothness multiplier per submesh")]
		public bool perSubMeshSmoothness;

		[Tooltip("Smoothness values per each submesh")]
		public SubMeshSettingsData[] subMeshSettings;

		public NormalSource normalSource;

		[Tooltip("The normal/bump map")]
		public Texture normalMap;

		[Tooltip("The normal map strength")]
		public float normalMapStrength;

		[Tooltip("Custom material property name for the normal map")]
		public string materialNormalMapPropertyName;

		[Tooltip("Custom material property name for the normal map strength")]
		public string materialNormalMapScalePropertyName;

		public OcclusionSource occlusionSource;

		[Tooltip("The occlusion map")]
		public Texture occlusionMap;

		[Tooltip("The occlusion strength")]
		[Range(0f, 1f)]
		public float occlusionStrength;

		[Tooltip("Custom material property name for the occlusion map")]
		public string materialOcclusionMapPropertyName;

		[Tooltip("Custom material property name for the occlusion strength")]
		public string materialOcclusionStrengthPropertyName;

		[Header("Raytracing Settings")]
		public bool overrideGlobalSettings;

		[Tooltip("Max number of samples used during the raymarch loop")]
		[Range(4f, 128f)]
		public int sampleCount;

		[HideInInspector]
		public float stepSize;

		[Tooltip("Maximum reflection distance")]
		public float maxRayLength;

		[Tooltip("Assumed thickness of geometry in the depth buffer before binary search")]
		public float thickness;

		[Tooltip("Number of refinements steps when a reflection hit is found")]
		[Range(0f, 16f)]
		public int binarySearchIterations;

		[Tooltip("Increase accuracy of reflection hit after binary search by discarding points farther than a reduced thickness.")]
		public bool refineThickness;

		[Tooltip("Assumed thickness of geometry in the depth buffer after binary search")]
		[Range(0.005f, 1f)]
		public float thicknessFine;

		[Tooltip("Reflection decay with distance to reflective point")]
		public float decay;

		[Range(0f, 1f)]
		[Tooltip("Reduces reflection based on view angle")]
		public float fresnel;

		[Min(0f)]
		[Tooltip("Ray dispersion with distance")]
		public float fuzzyness;

		[Tooltip("Makes sharpen reflections near objects")]
		public float contactHardening;

		[Tooltip("Jitter helps smoothing edges")]
		[Range(0f, 1f)]
		public float jitter;

		[Header("Special Effects")]
		public Vector2 uvDistortionSpeed;

		[Tooltip("Skybox reflection intensity multiplier for this object")]
		[Range(0f, 1f)]
		public float skyboxMultiplier;

		public ReflectionsExtension ReflectionsExtension;

		[NonSerialized]
		public readonly List<SSR_Renderer> ssrRenderers;

		[NonSerialized]
		public readonly List<Renderer> renderers;

		public static readonly List<Reflections> instances;

		public static bool needUpdateMaterials;

		public static Reflections currentEditingReflections;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnValidate()
		{
		}

		private void OnDestroy()
		{
		}

		public void UpdateMaterialPropertes()
		{
		}

		public void Refresh()
		{
		}

		private void OnDrawGizmos()
		{
		}

		public void ApplyRaytracingPreset(RaytracingPreset preset)
		{
		}
	}
}
