using System;
using System.Collections.Generic;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.BattleCharacter;
using Models.Models.BattleCharacterSlots;
using Models.Models.CrouchStandUp;
using Models.References;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class BattleCharacterTargetProvider : TargetActionsProvider
	{
		private readonly BattleCharacterModel _serverModel;

		private readonly BattleCharacterTargetActions _actions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CrouchStandUpModel _crouchStandUpModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly BattleModeDescription _battleMode;

		private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel;

		private readonly BattleCharacterSlotModel _battleCharacterSlotModel;

		private ValueTuple<ITargetAction, UnityRaycastTargetOptions> _cachedAction;

		public BattleCharacterTargetProvider(BattleCharacterEntityModel character, BattleCharacterTargetActions actions, IBattleEntitiesModel battleEntitiesModel, CrouchStandUpModel crouchStandUpModel, UnavailableTargetActionsKeys unavailableKeys, BattleModeDescription battleMode, ClanBattleTeamsCacheModel clanBattleTeamsCacheModel, BattleCharacterSlotModel battleCharacterSlotModel)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}
	}
}
