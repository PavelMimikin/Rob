using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class MeshWeightTransferCommand : RiggingCommand
	{
		[SerializeField]
		private BoneWeight[] backupBoneWeights;

		[SerializeField]
		private RiggingData transRiggingData;

		[SerializeField]
		private BoneWeight[] transBoneWeights;

		private Dictionary<int, int> sourceIndexToIndex;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public SkinnedMeshRenderer SkinnedMeshRenderer { get; set; }

		[field: SerializeField]
		public Matrix4x4 LocalToWorldMatrix { get; set; }

		[field: SerializeField]
		public bool IsRaycast { get; set; }

		[field: SerializeField]
		public float Range { get; set; }

		[field: SerializeField]
		public float BlurWeight { get; set; }

		public override void BackupData()
		{
		}

		public override void RestoreData()
		{
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		private void MixWeights(BoneWeight[] boneWeights, Vector3 barycentric, out List<int> indices, out List<float> weights)
		{
			indices = null;
			weights = null;
		}

		private void TransferWeight(Vector3[] vertices, Vector3[] normals, Vector4[] tangents, Vector2[] uv, Color[] colors, BoneWeight[] boneWeights, int[] indices, Vector3 barycentric, ref EdVertexHelper targetVertex)
		{
		}

		public MeshWeightTransferCommand()
		{
		}

		public MeshWeightTransferCommand(SkinnedMeshRenderer inSkinnedMeshRenderer, Matrix4x4 inLocalToWorldMatrix, float inRange, bool inIsRaycast, float inBlurWeight)
		{
		}
	}
}
