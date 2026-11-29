using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References;
using Models.References.Realm;

namespace Game.Shared;

public record FindSettlementCommand(SectorDescription Sector, SettlementDescription Settlement) : INetworkCommand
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

	public SettlementDescription Settlement { get; set; }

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
	public virtual bool Equals(FindSettlementCommand? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected FindSettlementCommand(FindSettlementCommand original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out SectorDescription Sector, out SettlementDescription Settlement)
	{
		Sector = null;
		Settlement = null;
	}
}
