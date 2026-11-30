using System.Collections.Generic;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Models.Models.LootObjectModel;
using Models.References.Battle;
using UnityEngine.Localization;

namespace Game.Battle.Entities.LocationLootables
{
	public static class LocationLootableRoleHints
	{
		public static HashSet<PlayerRoleDescription> GetAvailableForUseRoles(ILootObjectModel lootObjectModel)
		{
			return null;
		}

		public static void GetUnavailableTexts(UnavailableTargetActionsKeys keys, HashSet<PlayerRoleDescription> availableForUseRoles, out LocalizedString notification, out LocalizedString description)
		{
			notification = null;
			description = null;
		}

		public static void GetPlayerUnavailableTexts(UnavailableTargetActionsKeys keys, PlayerRoleDescription playerRole, ref LocalizedString notification, ref LocalizedString description)
		{
		}

		public static bool IsAvailableForRobber(HashSet<PlayerRoleDescription> availableForUseRoles)
		{
			return false;
		}
	}
}
