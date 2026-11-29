using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.Shared;

public record RespawnCommand() : ReviveCommand(null)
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
	public virtual bool Equals(RespawnCommand? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected RespawnCommand(RespawnCommand original)
		: base(null)
	{
	}
}
