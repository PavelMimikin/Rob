using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public class RotationCommand : UMXModelerCommandBase
{
	[SerializeField]
	private Matrix4x4 worldToLocalMat;

	[field: SerializeField]
	public EdMesh EdMesh { get; protected set; }

	[field: SerializeField]
	private Vector3 Position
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
	public Quaternion Rotation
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
	private Vector3 Scale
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
	public Vector3 PivotPos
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
	public Quaternion PivotRotation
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
	public int[] VertexIDs { get; set; }

	[field: SerializeField]
	public int[] FaceIDs { get; set; }

	[field: SerializeField]
	public int[] LoopIDs { get; set; }

	[field: SerializeField]
	public Vector3[] OriginalPositions { get; set; }

	[field: SerializeField]
	public int[] UpdateTriangulateFaceIDs { get; set; }

	public override EdBuildHint BuildHint => EdBuildHint.None;

	public bool UpdateFromToRotation(Vector3 fromDireciton, Vector3 toDirection, bool isRedo = false)
	{
		return false;
	}

	protected override void OnUndo(UMXCommandContext commandContext)
	{
	}

	protected override void OnExecute(UMXCommandContext commandContext)
	{
	}

	protected void UpdateLoops()
	{
	}

	protected override EdMesh GetEdMesh()
	{
		return null;
	}

	protected void InitTransform(Vector3 inPivotPos, Quaternion inPivotRotation)
	{
	}

	public RotationCommand(EdMesh inEdMesh, UModelerXEditableMesh modelerMesh, List<int> inVertexIDs, Vector3 inPivotPos)
	{
	}

	public RotationCommand(EdMesh inEdMesh, UModelerXEditableMesh modelerMesh, List<int> inVertexIDs, Vector3 inPivotPos, Quaternion inPivotRotation)
	{
	}
}
