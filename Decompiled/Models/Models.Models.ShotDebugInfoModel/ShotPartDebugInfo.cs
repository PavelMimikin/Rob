using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;

namespace Models.Models.ShotDebugInfoModel;

public record ShotPartDebugInfo(Vector3 From, Vector3 To, Vector3[] Hits)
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

	public Vector3 From { get; set; }

	public Vector3 To { get; set; }

	public Vector3[] Hits { get; set; }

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
	public virtual bool Equals(ShotPartDebugInfo? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ShotPartDebugInfo(ShotPartDebugInfo original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out Vector3 From, out Vector3 To, out Vector3[] Hits)
	{
		From = default;
		To = default;
		Hits = null;
	}
}
