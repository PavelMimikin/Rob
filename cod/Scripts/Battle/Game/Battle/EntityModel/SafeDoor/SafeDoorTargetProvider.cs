using System;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.EntityModel.Player;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.CharacterSlotsModel;
using Models.Models.KinematicObjectsController;
using Models.Models.SafeDoor;
using Models.References.Safe;
using UnityEngine;

namespace Game.Battle.EntityModel.SafeDoor
{
	public class SafeDoorTargetProvider : TargetProvider
	{
		private readonly SafeDoorView _view;

		private readonly SafeDoorModel _safeDoorModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly SafeDoorTargetActions _actions;

		private readonly ITargetObject _targetObject;

		private readonly TargetLocalizedItem _safeDoorTargetName;

		private readonly TargetLocalizedItem _drillTargetName;

		private readonly HintTipKeys _hintTipKeys;

		private readonly ICharacterSlotsModel _characterSlotsModel;

		private readonly ReadOnly.Dictionary<int, KinematicObjectsControllerModel> _kinematicObjectsControllers;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly UnlockSafeDoorConfig _unlockSafeDoorConfig;

		[TupleElementNames(new string[] { "targetAction", "collider" })]
		private ValueTuple<ITargetAction, Collider> _wasTargetAndCollider;

		public SafeDoorTargetProvider(SafeDoorView view, SafeDoorModel safeDoorModel, BattleModel battleModel, SafeDoorTargetActions actions, BattleScreenContent battleScreenContent, ITargetObject targetObject, TargetLocalizedItem safeDoorTargetName, TargetLocalizedItem drillTargetName, HintTipKeys hintTipKeys)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}

		private ITargetAction GetSetDrillTargetAction(PlayerEntityModel player)
		{
			return null;
		}

		private ITargetAction GetRemoveDrillTargetAction(PlayerEntityModel player)
		{
			return null;
		}
	}
}
