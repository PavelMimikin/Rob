using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public class TranslateElementCommand : UMXModelerCommandBase
{
	[SerializeField]
	private Matrix4x4 worldToLocalMat;

	private Dictionary<int, (int uvChannel, List<BarycentricCoords> barycentricCoords)> UVFaceDictionary;

	public override EdBuildHint BuildHint => EdBuildHint.None;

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
	private Quaternion Rotation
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
	public Vector3 RedoPivotPos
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
	public int[] TestLoopIDs { get; set; }

	[field: SerializeField]
	public Vector3[] OriginalPositions { get; set; }

	[field: SerializeField]
	public int[] SoftVertexIDs { get; set; }

	[field: SerializeField]
	public float[] SoftVertexWeights { get; set; }

	[field: SerializeField]
	public Vector3[] SoftOriginalPositions { get; set; }

	[field: SerializeField]
	public int[] UpdateTriangulateFaceIDs { get; set; }

	[field: SerializeField]
	public int[] CheckTriangulateFaceIDs { get; set; }

	[field: SerializeField]
	public bool PreserveUV { get; set; }

	[field: SerializeField]
	public int[] UVIDs { get; set; }

	[field: SerializeField]
	public Vector2[] OriginalUVs { get; set; }

	[field: SerializeField]
	public Vector2[] TransUVs { get; set; }

	public bool UpdatePosition(Vector3 inPosition, Quaternion inRotation, Vector3 inScale, bool isRedo = false)
	{
		return false;
	}

	protected override void OnUndo(UMXCommandContext commandContext)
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

	public TranslateElementCommand(EdMesh inEdMesh, UModelerXEditableMesh modelerMesh, List<int> inVertexIDs, Dictionary<int, float> inSoftVertices, Vector3 inPivotPos)
	{
	}

	public TranslateElementCommand(EdMesh inEdMesh, UModelerXEditableMesh modelerMesh, List<int> inVertexIDs, Dictionary<int, float> inSoftVertices, Vector3 inPivotPos, Quaternion inPivotRotation, bool preserveUV)
	{
	}

	protected override void OnExecute(UMXCommandContext commandContext)
	{
	}
}
