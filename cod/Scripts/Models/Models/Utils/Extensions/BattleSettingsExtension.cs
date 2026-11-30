using System.Collections.Generic;
using Models.References;
using Models.References.BattlePartyMode;
using Models.References.Location;

namespace Models.Utils.Extensions
{
	public static class BattleSettingsExtension
	{
		public static bool TryGetBattleSettings(this BattleSettingsConfig config, BattleModeDescription battleMode, BattlePartyModeDescription battlePartyMode, LocationDescription location, out BattleSettingsDescription battleSettings)
		{
			battleSettings = null;
			return false;
		}

		public static BattleSettingsDescription GetBattleSettings(this BattleSettingsConfig config, BattleModeDescription battleMode, BattlePartyModeDescription battlePartyMode, LocationDescription location)
		{
			return null;
		}

		private static BattleSettingsDescription GetBattleSettingsByParams(BattleSettingsConfig config, BattleModeDescription battleMode, BattlePartyModeDescription battlePartyMode, LocationDescription location)
		{
			return null;
		}

		private static BattleSettingsDescription GetMatchmakingBattleSettings(IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription> battleSettingsDictionary, BattleModeDescription battleMode, LocationDescription location, BattlePartyModeDescription battlePartyMode)
		{
			return null;
		}
	}
}
