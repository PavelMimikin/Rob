using System;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace Game.Battle.Map;

public record MapTerrainPoint(Vector2 Pos) : MapPoint(default, Dimension.Vector2)
{
	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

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

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public virtual bool Equals(MapTerrainPoint? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected MapTerrainPoint(MapTerrainPoint original)
		: base(default, Dimension.Vector2)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
	}

	[CompilerGenerated]
	public void Deconstruct(out Vector2 Pos)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Pos = default;
	}
}
