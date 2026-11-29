using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.Shared;

public record RespawnOnGlobalMapCommand() : ReviveCommand(null)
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
	public virtual bool Equals(RespawnOnGlobalMapCommand? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected RespawnOnGlobalMapCommand(RespawnOnGlobalMapCommand original)
		: base(null)
	{
	}
}
