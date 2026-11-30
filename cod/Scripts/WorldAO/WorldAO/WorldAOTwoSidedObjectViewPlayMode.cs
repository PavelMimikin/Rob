using System.Collections.Generic;
using UnityEngine;

namespace WorldAO
{
	public class WorldAOTwoSidedObjectViewPlayMode : MonoBehaviour
	{
		private static readonly List<Material> _reusedSharedMaterialsBuffer;

		[field: SerializeField]
		public WorldAOTwoSidedObjectRuntimeData RuntimeData { get; set; }

		[field: SerializeField]
		public Vector4 Position { get; set; }

		[field: SerializeField]
		public Vector4 Normal { get; set; }

		[field: SerializeField]
		public float Intensity { get; set; }

		private void Awake()
		{
		}

		private void SetupMaterialProperties(Renderer renderer)
		{
		}

		private void SetupShaderData(Material material)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
