using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.BattlePartyMode;

namespace Models.ReferencesProject.Descriptions.BattlePartyMode
{
	public static class BattlePartyFilterDescriptions
	{
		private static readonly Enum<BattlePartyFilterDescription> _enum;

		[CompilerGenerated]
		private static readonly BattlePartyFilterDescription _003CAny_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattlePartyFilterDescription _003CSolo_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattlePartyFilterDescription _003CParty_003Ek__BackingField;

		public static ReadOnlyEnum<BattlePartyFilterDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static BattlePartyFilterDescription Any
		{
			[CompilerGenerated]
			get
			{
				return _003CAny_003Ek__BackingField;
			}
		}

		public static BattlePartyFilterDescription Solo
		{
			[CompilerGenerated]
			get
			{
				return _003CSolo_003Ek__BackingField;
			}
		}

		public static BattlePartyFilterDescription Party
		{
			[CompilerGenerated]
			get
			{
				return _003CParty_003Ek__BackingField;
			}
		}

		private static BattlePartyFilterDescription New(string id, HashSet<BattlePartyModeDescription> options)
		{
			return null;
		}
	}
}
