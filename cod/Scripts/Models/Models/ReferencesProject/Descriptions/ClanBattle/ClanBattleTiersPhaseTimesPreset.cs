using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.ClanBattle;

namespace Models.ReferencesProject.Descriptions.ClanBattle
{
	public class ClanBattleTiersPhaseTimesPreset : IEquatable<ClanBattleTiersPhaseTimesPreset>
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public ClanBattlePhaseTimesConfig Tier1 { get; set; }

		public ClanBattlePhaseTimesConfig Tier2 { get; set; }

		public ClanBattlePhaseTimesConfig Tier3 { get; set; }

		public ClanBattleTiersPhaseTimesPreset(ClanBattlePhaseTimesConfig Tier1, ClanBattlePhaseTimesConfig Tier2, ClanBattlePhaseTimesConfig Tier3)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(ClanBattleTiersPhaseTimesPreset left, ClanBattleTiersPhaseTimesPreset right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ClanBattleTiersPhaseTimesPreset left, ClanBattleTiersPhaseTimesPreset right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(ClanBattleTiersPhaseTimesPreset other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ClanBattleTiersPhaseTimesPreset([System.Runtime.CompilerServices.Nullable(1)] ClanBattleTiersPhaseTimesPreset original)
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
}
