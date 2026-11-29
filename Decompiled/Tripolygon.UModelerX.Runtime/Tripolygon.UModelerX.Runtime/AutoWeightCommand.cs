using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public class AutoWeightCommand : RiggingCommand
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
	public float BlendWidth { get; set; }

	[field: SerializeField]
	public float NormalBias { get; set; }

	public override void BackupData()
	{
	}

	public override void RestoreData()
	{
	}

	private static int FindNearestBone(Vector3 p, Vector3 n, List<RiggingBoneTree.RiggingBone> lines, List<RiggingBoneTree.RiggingBone> bindbones, float normalBias)
	{
		return 0;
	}

	private static ulong Hash(int idx1, int idx2)
	{
		return 0uL;
	}

	private static void AddEdge(HashSet<ulong> list, int idx1, int idx2)
	{
	}

	private static float MinDistance(Vector3 v, List<Vector3> point)
	{
		return 0f;
	}

	private static void SpreadWeight(Vector3[] vertices, BoneWeight[] boneweight, List<int> vtx, List<Vector3> point, int bone, float length)
	{
	}

	private static BoneWeight[] BlurBlendWeights(Vector3[] vertices, int[] boneindex, int boundcount, int[] triangles, float blendlength)
	{
		return null;
	}

	private bool IsExcludeWeight(RiggingBoneTree.RiggingBone bone)
	{
		return false;
	}

	private bool IsExcludeWeight(RiggingBoneTree.RiggingBone bone, RiggingData transRiggingData)
	{
		return false;
	}

	private bool ApplyAutoWeight(float blurrange, float normalBias)
	{
		return false;
	}

	protected override void OnExecute(UMXCommandContext commandContext)
	{
	}

	public int CountBones()
	{
		return 0;
	}

	public AutoWeightCommand()
	{
	}

	public AutoWeightCommand(Matrix4x4 inLocalToWorldMatrix, float blendWidth, float normalBias)
	{
	}
}
