using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public abstract class MeshTransferCommand : UMXModelerCommandBase
{
	public enum TransferOption
	{
		NearestFaceCorner
	}

	public enum TransferData
	{
		Normal
	}

	public override EdBuildHint BuildHint => EdBuildHint.None;

	public abstract EdBuildHint MarkHint { get; }

	protected abstract MeshTransferUtil.TransferLoop transferLoop { get; }

	[field: SerializeField]
	public Mesh Mesh { get; set; }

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

	protected override void OnExecute(UMXCommandContext commandContext)
	{
	}
}
