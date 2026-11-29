using System;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace Game.Battle.Map;

public abstract record MapPoint(Vector3 Position, Dimension Dimension)
{
	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	public Vector3 Position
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

	public Dimension Dimension { get; set; }

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public virtual bool Equals(MapPoint? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected MapPoint(MapPoint original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out Vector3 Position, out Dimension Dimension)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Position = default;
		Dimension = default;
	}
}
