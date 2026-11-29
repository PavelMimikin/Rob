using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public class CreateUVCommand : UMXModelerCommandBase
{
	[SerializeField]
	private int newUVID;

	public override EdBuildHint BuildHint => EdBuildHint.None;

	[field: SerializeField]
	public int VertexID { get; set; }

	[field: SerializeField]
	public Vector2 UVPos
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
	public int NewUVID { get; private set; }

	protected override void OnExecute(UMXCommandContext commandContext)
	{
	}

	protected override void OnUndo(UMXCommandContext commandContext)
	{
	}

	public override void BackupData()
	{
	}

	public CreateUVCommand()
	{
	}

	public CreateUVCommand(int inVertexID, Vector2 inUVPos)
	{
	}
}
