using System;
using System.Runtime.CompilerServices;

namespace Game.Shared;

public abstract record ReviveCommand : INetworkCommand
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
	public virtual bool Equals(ReviveCommand? other)
	{
		return false;
	}
}
