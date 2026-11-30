using System.Runtime.CompilerServices;
using AK.Wwise;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BecomeRobber;
using Game.Battle.Entities.Car.Models;
using Game.Battle.Target;
using Game.Global.Notification;
using Game.Global.Party;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.CharacterSlotsModel;
using Models.Models.ClanBattleCharacterTeamModel;
using Models.Models.Helicopter;
using Models.Prediction.BattleInput;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Helicopter
{
	public class HelicopterTrunkTargetActions
	{
		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ObserverRequestModel _observerRequestModel;

		private readonly HelicopterModel _helicopterModel;

		private readonly Event _dropSound;

		private readonly BattleInputModel _battleInputModel;

		private readonly GameObject _trunkSoundEmitter;

		private readonly CarTrunkDistanceOpenModel _carTrunkDistanceOpenModel;

		private readonly PartyModel _partyModel;

		private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly ICharacterSlotsModel _characterSlotsModel;

		private readonly IClanBattleCharacterTeamModel _clanBattleCharacterTeamModel;

		[CompilerGenerated]
		private readonly ITargetAction _003CInteract_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003COpen_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CPutCargo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CRefill_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UnavailableTargetAction _003CUnavailableInteraction_003Ek__BackingField;

		public ITargetAction Interact
		{
			[CompilerGenerated]
			get
			{
				return _003CInteract_003Ek__BackingField;
			}
		}

		public TargetAction Open
		{
			[CompilerGenerated]
			get
			{
				return _003COpen_003Ek__BackingField;
			}
		}

		public TargetAction PutCargo
		{
			[CompilerGenerated]
			get
			{
				return _003CPutCargo_003Ek__BackingField;
			}
		}

		public TargetAction Refill
		{
			[CompilerGenerated]
			get
			{
				return _003CRefill_003Ek__BackingField;
			}
		}

		public UnavailableTargetAction UnavailableInteraction
		{
			[CompilerGenerated]
			get
			{
				return _003CUnavailableInteraction_003Ek__BackingField;
			}
		}

		public HelicopterTrunkTargetActions(BattleModel battleModel, HelicopterModel helicopterModel, Event dropSound, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, TargetPriorityViewDescription targetPriorityViewDescription, IBattleEntitiesModel battleEntitiesModel, GameObject trunkSoundEmitter, LocalizationKeys localizationKeys, PartyModel partyModel)
		{
		}

		private void RefillAmmoWithCopCarTrunk()
		{
		}

		private bool CanTakeCargo()
		{
			return false;
		}

		private bool CanOpenTrunk()
		{
			return false;
		}

		private void UnavailableOpenTrunk()
		{
		}

		private void UnavailableTakeCargoTrunk()
		{
		}

		private void OpenTrunk()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}

		private void PutCargoInTrunk()
		{
		}

		private void TakeCargo()
		{
		}

		public bool HasAccessToTrunk()
		{
			return false;
		}
	}
}
