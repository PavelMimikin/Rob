using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References;

namespace Game.Shared;

public record SwitchRegionCommand(RegionClusterDescription Region) : INetworkCommand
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

	public RegionClusterDescription Region { get; set; }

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
	public virtual bool Equals(SwitchRegionCommand? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected SwitchRegionCommand(SwitchRegionCommand original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out RegionClusterDescription Region)
	{
		Region = null;
	}
}
