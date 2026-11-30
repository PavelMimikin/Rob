using System.Collections.Generic;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Models.References.Battle;
using UnityEngine.Localization;

namespace Game.Battle.Target
{
	public static class AvailableForUseRolesHints
	{
		public static bool TryGetUnavailableTexts(UnavailableTargetActionsKeys keys, HashSet<PlayerRoleDescription> availableForUseRoles, out LocalizedString notification, out LocalizedString description)
		{
			notification = null;
			description = null;
			return false;
		}
	}
}
