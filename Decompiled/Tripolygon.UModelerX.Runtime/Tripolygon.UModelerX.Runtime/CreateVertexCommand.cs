using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public class CreateVertexCommand : UMXModelerCommandBase
{
	[SerializeField]
	private int newVertexID;

	public override EdBuildHint BuildHint => EdBuildHint.None;

	[field: SerializeField]
	public Vector3 Pos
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
	public int NewVertexID { get; private set; }

	protected override void OnExecute(UMXCommandContext commandContext)
	{
	}

	protected override void OnUndo(UMXCommandContext commandContext)
	{
	}

	public CreateVertexCommand()
	{
	}

	public CreateVertexCommand(Vector3 inPos)
	{
	}
}
