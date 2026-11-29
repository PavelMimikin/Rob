using System;
using System.Runtime.CompilerServices;

namespace Game.Targets;

public abstract record TargetName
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

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	public virtual bool Equals(TargetName? other)
	{
		return false;
	}
}
