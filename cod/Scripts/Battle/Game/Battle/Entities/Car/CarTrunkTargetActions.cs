using System.Runtime.CompilerServices;
using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BecomeRobber;
using Game.Battle.Car;
using Game.Battle.Entities.Car.Models;
using Game.Battle.Entities.DeferredOpen;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Clan.Model;
using Game.Global.Codex.Models;
using Game.Global.Notification;
using Game.Global.Party;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.BreachEntity;
using Models.Models.BreachStateEntity;
using Models.Models.CharacterSlotsModel;
using Models.Models.ClanBattleCharacterTeamModel;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.SettlementHelperModel;
using Models.Models.WorldEntities;
using Models.Prediction.BattleInput;
using Models.References;
using Models.References.Vehicle.Trunk;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Car
{
	public class CarTrunkTargetActions
	{
		private readonly BattleModel _battleModel;

		private readonly BreachStateEntityModel _breachStateEntityModel;

		private readonly CarInventoryModel _carInventoryModel;

		private readonly CarViewDescriptions _carViewDescriptions;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ObserverRequestModel _observerRequestModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly IPartyMemberAccessModel _partyMemberAccessModel;

		private readonly GameObject _trunkSoundEmitter;

		private readonly CarTrunkDistanceOpenModel _carTrunkDistanceOpenModel;

		private readonly PartyModel _partyModel;

		private readonly ClanModel _clanModel;

		private readonly INow _now;

		private readonly ClientCodexModel _clientCodexModel;

		private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly ISettlementHelperModel _settlementHelperModel;

		private readonly BreachEntityModel _breachEntity;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly BattleModeDescription _battleMode;

		private readonly ICharacterSlotsModel _characterSlotsModel;

		private readonly IClanBattleCharacterTeamModel _clanBattleCharacterTeamModel;

		private readonly DeferredOpenModel _deferredOpenModel;

		private readonly LocalizationKeys _localizationKeys;

		private readonly CarUpgradesHolderOpenModel _carUpgradesHolderOpenModel;

		[CompilerGenerated]
		private readonly ITargetAction _003CInteract_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITargetAction _003CRepairInteract_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CCopRepair_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITargetAction _003CBurglarInteract_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CRefill_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CPutCargo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003COpen_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CBreach_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UnavailableTargetAction _003CUnavailableBreach_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UnavailableTargetAction _003CUnavailableBreachCitizen_003Ek__BackingField;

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

		public ITargetAction RepairInteract
		{
			[CompilerGenerated]
			get
			{
				return _003CRepairInteract_003Ek__BackingField;
			}
		}

		public TargetAction CopRepair
		{
			[CompilerGenerated]
			get
			{
				return _003CCopRepair_003Ek__BackingField;
			}
		}

		public ITargetAction BurglarInteract
		{
			[CompilerGenerated]
			get
			{
				return _003CBurglarInteract_003Ek__BackingField;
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

		public TargetAction PutCargo
		{
			[CompilerGenerated]
			get
			{
				return _003CPutCargo_003Ek__BackingField;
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

		public TargetAction Breach
		{
			[CompilerGenerated]
			get
			{
				return _003CBreach_003Ek__BackingField;
			}
		}

		public UnavailableTargetAction UnavailableBreach
		{
			[CompilerGenerated]
			get
			{
				return _003CUnavailableBreach_003Ek__BackingField;
			}
		}

		public UnavailableTargetAction UnavailableBreachCitizen
		{
			[CompilerGenerated]
			get
			{
				return _003CUnavailableBreachCitizen_003Ek__BackingField;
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

		public CarTrunkTargetActions(GlobalModel globalModel, BattleModel battleModel, BreachStateEntityModel breachStateEntityModel, CarInventoryModel carInventoryModel, BattleScreenContent battleScreenContent, IBattleEntitiesModel battleEntitiesModel, GameObject trunkSoundEmitter, INow now)
		{
		}

		private bool CanOpenUpgrades(VehicleTrunkInventorySettingsDescription trunkInventorySettingsDescription, CarInventoryModel carInventoryModel)
		{
			return false;
		}

		private void OpenUpgrades()
		{
		}

		private void UnavailableToManage()
		{
		}

		private bool CanManage()
		{
			return false;
		}

		private bool TryGetInvalidOpenInventoryNotification(out LocalizedString invalidNotification)
		{
			invalidNotification = null;
			return false;
		}

		private void UnavailableRepairTrunk()
		{
		}

		private bool CanRepairTrunk()
		{
			return false;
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

		private void RefillAmmoWithCopCarTrunk()
		{
		}

		private void PutCargoInTrunk()
		{
		}

		private void TakeCargo()
		{
		}

		private void RepairTrunk()
		{
		}

		private void BreachTrunk()
		{
		}

		private void UnavailableBreachTrunk()
		{
		}

		private void UnavailableBreachTrunkCitizen()
		{
		}

		private void UnavailableInteractionTrunk()
		{
		}

		public bool HasAccessToTrunk()
		{
			return false;
		}

		public bool IsOwnerTrunk()
		{
			return false;
		}
	}
}
