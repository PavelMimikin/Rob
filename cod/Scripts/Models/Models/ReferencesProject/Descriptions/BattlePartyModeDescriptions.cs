using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.BattlePartyMode;

namespace Models.ReferencesProject.Descriptions
{
	public static class BattlePartyModeDescriptions
	{
		private static readonly Enum<BattlePartyModeDescription> _enum;

		[CompilerGenerated]
		private static readonly BattlePartyModeDescription _003CSolo_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattlePartyModeDescription _003CParty_003Ek__BackingField;

		public static ReadOnlyEnum<BattlePartyModeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static BattlePartyModeDescription Solo
		{
			[CompilerGenerated]
			get
			{
				return _003CSolo_003Ek__BackingField;
			}
		}

		public static BattlePartyModeDescription Party
		{
			[CompilerGenerated]
			get
			{
				return _003CParty_003Ek__BackingField;
			}
		}

		private static BattlePartyModeDescription New(string id)
		{
			return null;
		}
	}
}
