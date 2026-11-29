using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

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

	public override EdBuildHint BuildHint => EdBuildHint.None;

	[field: SerializeField]
	public SkinnedMeshRenderer SkinnedMeshRenderer { get; set; }

	[field: SerializeField]
	public Matrix4x4 LocalToWorldMatrix
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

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
