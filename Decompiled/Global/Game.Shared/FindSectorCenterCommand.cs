using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Realm;

namespace Game.Shared;

public record FindSectorCenterCommand(SectorDescription Sector) : INetworkCommand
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

	public SectorDescription Sector { get; set; }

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
	public virtual bool Equals(FindSectorCenterCommand? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected FindSectorCenterCommand(FindSectorCenterCommand original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out SectorDescription Sector)
	{
		Sector = null;
	}
}
