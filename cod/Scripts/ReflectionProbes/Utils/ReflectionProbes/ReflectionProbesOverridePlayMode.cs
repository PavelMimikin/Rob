using System.Collections.Generic;
using UnityEngine;

namespace Utils.ReflectionProbes
{
	public class ReflectionProbesOverridePlayMode : MonoBehaviour
	{
		private readonly Dictionary<Renderer, List<int>> _materialIndices;

		private static readonly List<Material> _reusedSharedMaterialsBuffer;

		[field: SerializeField]
		public ReflectionProbeShaderData OverrideReflectionProbeShaderData { get; set; }

		[field: SerializeField]
		public List<ReflectionProbesRendererRuntimeData> ReflectionProbesRendererRuntimeDatas { get; set; }

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void SetupMaterials(Renderer renderer)
		{
		}

		private void SetShaderData(Material material)
		{
		}
	}
}
