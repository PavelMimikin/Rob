using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Models.References.Clan;

public record ClanPresetConfig(long CreateClanCooldown, long JoinClanCooldown)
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

	public long CreateClanCooldown { get; set; }

	public long JoinClanCooldown { get; set; }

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
	public virtual bool Equals(ClanPresetConfig? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ClanPresetConfig(ClanPresetConfig original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out long CreateClanCooldown, out long JoinClanCooldown)
	{
		CreateClanCooldown = default;
		JoinClanCooldown = default;
	}
}
