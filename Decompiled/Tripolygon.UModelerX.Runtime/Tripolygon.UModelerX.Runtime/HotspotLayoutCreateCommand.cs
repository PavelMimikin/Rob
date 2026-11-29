using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public class HotspotLayoutCreateCommand : HotspotCommand
{
	[SerializeField]
	private HotspotLayout hotspotLayoutData;

	[field: SerializeField]
	public Vector2 Pos0
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		internal set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: SerializeField]
	public Vector2 Pos1
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		internal set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public int NewHostpotLayoutIndex => 0;

	protected override void OnExecute(UMXCommandContext commandContext)
	{
	}

	public void UpdatePos()
	{
	}

	protected override void OnUndo(UMXCommandContext commandContext)
	{
	}
}
