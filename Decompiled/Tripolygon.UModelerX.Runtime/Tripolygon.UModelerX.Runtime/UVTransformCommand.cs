using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public class UVTransformCommand : UVPositionCommand
{
	public override EdBuildHint BuildHint => EdBuildHint.None;

	[field: SerializeField]
	public Vector2 Pos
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
	public float Rot { get; set; }

	[field: SerializeField]
	public Vector2 Scale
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
	public Vector2 PivotPos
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
	public float WorldSnap { get; set; }

	[field: SerializeField]
	public float IncreamentSnap { get; set; }

	[field: SerializeField]
	public Vector2 PixelSize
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
	public bool CenterPixel { get; set; }

	protected override void OnExecute(UMXCommandContext commandContext)
	{
	}

	protected override void OnUndo(UMXCommandContext commandContext)
	{
	}

	public void UpdatePosition(bool isRedoing)
	{
	}

	private UVTransformCommand()
	{
	}

	public UVTransformCommand(UModelerXEditableMesh modelerMesh, IEnumerable<int> inUVIDs, int uvChannel = -1)
	{
	}

	public UVTransformCommand(UModelerXEditableMesh modelerMesh, int inFaceID, int uvChannel)
	{
	}

	public UVTransformCommand(UModelerXEditableMesh modelerMesh, IEnumerable<int> inUVIDs, Vector2 inPivotPos)
	{
	}
}
