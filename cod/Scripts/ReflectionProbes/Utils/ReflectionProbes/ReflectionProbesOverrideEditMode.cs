using System.Collections.Generic;
using UnityEngine;
using Utils.SkySystem;

namespace Utils.ReflectionProbes
{
	[ExecuteInEditMode]
	public class ReflectionProbesOverrideEditMode : MonoBehaviour
	{
		private static MaterialPropertyBlock _materialPropertyBlock;

		public ReflectionProbesOverrideMode Mode;

		public ReflectionProbe ReflectionProbe;

		public Cubemap Cubemap;

		[Range(0f, 10f)]
		public float CubemapIntensity;

		public bool UseSkyController;

		public List<GameObject> TargetGameObjects;

		public List<MeshRenderer> TargetMeshRenderers;

		public List<Material> TargetMaterials;

		public List<MeshRenderer> OutsideGlass;

		public List<MeshRenderer> InsideGlass;

		private List<MeshRenderer> _actualTargetMeshRenderers;

		private SkyController _skyController;

		public SkyController SkyController
		{
			get
			{
				return null;
			}
		}

		public bool TryGetReflectionProbeShaderData(out ReflectionProbeShaderData reflectionProbeShaderData)
		{
			reflectionProbeShaderData = default(ReflectionProbeShaderData);
			return false;
		}

		public List<MeshRenderer> GetActualTargetMeshRenderers()
		{
			return null;
		}

		public void ActualizeRenderers()
		{
		}

		private void OnEnable()
		{
		}

		private void Update()
		{
		}

		private void OnDisable()
		{
		}

		private static void SetupDisabled(List<MeshRenderer> meshRenderers)
		{
		}

		private void SetupSingleMode(List<MeshRenderer> meshRenderers, ReflectionProbeShaderData reflectionProbeShaderData)
		{
		}

		private void SetupSingleMode(List<MeshRenderer> meshRenderers, Cubemap cubemap, float intensity)
		{
		}

		private static MaterialPropertyBlock GetMaterialPropertyBlock()
		{
			return null;
		}

		private static void RemoveMaterialPropertyBlockOnRenderers(List<MeshRenderer> meshRenderers)
		{
		}

		private bool MeshRendererHasTargetMaterial(MeshRenderer meshRenderer)
		{
			return false;
		}

		private static float GetShaderOverrideMode(ReflectionProbesOverrideMode reflectionProbesOverrideMode)
		{
			return 0f;
		}
	}
}
