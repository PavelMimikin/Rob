using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.ClanBattle;

namespace Models.ReferencesProject.Descriptions.ClanBattle;

public record ClanBattleTiersPhaseTimesPreset(ClanBattlePhaseTimesConfig Tier1, ClanBattlePhaseTimesConfig Tier2, ClanBattlePhaseTimesConfig Tier3)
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

	public ClanBattlePhaseTimesConfig Tier1 { get; set; }

	public ClanBattlePhaseTimesConfig Tier2 { get; set; }

	public ClanBattlePhaseTimesConfig Tier3 { get; set; }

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
	public virtual bool Equals(ClanBattleTiersPhaseTimesPreset? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ClanBattleTiersPhaseTimesPreset(ClanBattleTiersPhaseTimesPreset original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out ClanBattlePhaseTimesConfig Tier1, out ClanBattlePhaseTimesConfig Tier2, out ClanBattlePhaseTimesConfig Tier3)
	{
		Tier1 = null;
		Tier2 = null;
		Tier3 = null;
	}
}
