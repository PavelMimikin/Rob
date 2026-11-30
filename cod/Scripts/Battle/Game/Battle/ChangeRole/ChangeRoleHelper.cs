using Game.Global.Party;
using Models.Models.BattleCharacter;
using Models.Models.InteractRaycast;
using Models.Utils.Extensions;
using UnityEngine.Localization;

namespace Game.Battle.ChangeRole
{
	public static class ChangeRoleHelper
	{
		public static bool AnyMemberPartyDisabled(PartyModel partyModel)
		{
			return false;
		}

		public static bool AnyMemberPartySwimming(PartyModel partyModel)
		{
			return false;
		}

		public static bool AnyMemberPartyDetained(PartyModel partyModel)
		{
			return false;
		}

		public static bool CanBecomeCopOrCitizen(BattleModel battleModel, PartyModel party, LocalizationKeys localizationKeys, InteractRaycastModel interactRaycastModel, out LocalizedString invalidNotify)
		{
			invalidNotify = null;
			return false;
		}

		private static LocalizedString GetInvalidNotify(CopChangeRoleExtension.CheckCharacterError error, bool isPlayer, BattleCharacterModel player, LocalizationKeys localizationKeys)
		{
			return null;
		}

		public static LocalizedString GetCopErrorsResponse(LocalizationKeys localizationKeys, string messageName, string reason)
		{
			return null;
		}
	}
}
