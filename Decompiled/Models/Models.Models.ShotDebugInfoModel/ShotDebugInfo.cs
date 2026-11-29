using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.HitBox.Data;

namespace Models.Models.ShotDebugInfoModel;

public record ShotDebugInfo(long TickIndex, Vector3 Position, Vector3 LookDirection, ShotPartDebugInfo[] Parts, HitBoxShapesData HitBoxShapesData)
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

	public long TickIndex { get; set; }

	public Vector3 Position { get; set; }

	public Vector3 LookDirection { get; set; }

	public ShotPartDebugInfo[] Parts { get; set; }

	public HitBoxShapesData HitBoxShapesData { get; set; }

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
	public virtual bool Equals(ShotDebugInfo? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ShotDebugInfo(ShotDebugInfo original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out long TickIndex, out Vector3 Position, out Vector3 LookDirection, out ShotPartDebugInfo[] Parts, out HitBoxShapesData HitBoxShapesData)
	{
		TickIndex = default;
		Position = default;
		LookDirection = default;
		Parts = null;
		HitBoxShapesData = null;
	}
}
