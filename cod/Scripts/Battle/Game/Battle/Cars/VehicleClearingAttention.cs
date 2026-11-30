using System;
using Framework.Core.Collections;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.EntityModel.Player;
using Game.Global;
using Game.Global.Localization;
using Game.Global.ModalDialog;
using Game.Global.Party;
using Models.Models.BattleCharacter;
using Models.Models.CarUpgradesSlots;
using Models.Models.InteractEntity;
using Models.Models.PlayerBattle;
using Models.Models.Plot;
using Models.Models.PlotCarGarage;
using Models.Models.PlotVehicleModel;
using Models.Models.WorldEntities;
using Models.References.Car;
using Models.References.Vehicle;
using UI;
using UnityEngine.Localization;

namespace Game.Battle.Cars
{
	public static class VehicleClearingAttention
	{
		public static bool TryShowAttentionByVehicle(GlobalModel globalModel, PlotModel plotModel, BattleModel battleModel, InputActions inputActions, NotificationKeys notificationKeys, GlobalLocalizationKeys globalLocalizationKeys, Action onOkClickAction, IInteractEntityModel interactEntityModel, VehicleTypeDescription vehicleTypeDescription, bool despawnsRentedVehicle = true)
		{
			return false;
		}

		public static bool TryShowAttentionRemoveHelicopter(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, InputActions inputActions, NotificationKeys notificationKeys, GlobalLocalizationKeys globalLocalizationKeys, Action onOkClickAction, IInteractEntityModel interactEntityModel, VehicleTypeDescription vehicleTypeDescription)
		{
			return false;
		}

		public static bool TryShowAttentionByPartyVehicle(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, InputActions inputActions, NotificationKeys notificationKeys, GlobalLocalizationKeys globalLocalizationKeys, Action onOkClickAction, IInteractEntityModel interactEntityModel, VehicleTypeDescription vehicleTypeDescription)
		{
			return false;
		}

		public static bool TryShowAttentionForUnsetCarBench(GlobalModel globalModel, IPlotVehicleModel plotVehicleModel, IBattleEntitiesModel battleEntitiesModel, ModalDialogModel modalDialogModel, InputActions inputActions, LocalizationKeys localizationKeys, GlobalLocalizationKeys globalLocalizationKeys, Action onOkClickAction, IInteractEntityModel interactEntityModel, bool isRemovePlotVehicle, VehicleOwnersModel vehicleOwnersModel)
		{
			return false;
		}

		public static bool CheckShowAttentionRemoveVehicle(GlobalModel globalModel, IPlotVehicleModel plotVehicleModel, PlayerBattleModel playerBattleModel, IBattleEntitiesModel battleEntitiesModel, InputActions inputActions, LocalizationKeys localizationKeys, GlobalLocalizationKeys globalLocalizationKeys, Action onOkClickAction, IInteractEntityModel interactEntityModel)
		{
			return false;
		}

		public static bool CheckShowAttentionReuseVehicle(GlobalModel globalModel, IPlotVehicleModel plotVehicleModel, PlayerBattleModel playerBattleModel, IBattleEntitiesModel battleEntitiesModel, InputActions inputActions, LocalizationKeys localizationKeys, GlobalLocalizationKeys globalLocalizationKeys, Action onOkClickAction, VehicleOwnersModel vehicleOwnersModel, IInteractEntityModel interactEntityModel)
		{
			return false;
		}

		public static bool CheckShowAttentionReplaceVehicle(GlobalModel globalModel, IPlotVehicleModel plotVehicleModel, CarSlotDescription newCar, PlayerBattleModel playerBattleModel, IBattleEntitiesModel battleEntitiesModel, InputActions inputActions, LocalizationKeys localizationKeys, Text description, GlobalLocalizationKeys globalLocalizationKeys, Action onOkClickAction, VehicleOwnersModel vehicleOwnersModel, IInteractEntityModel interactEntityModel)
		{
			return false;
		}

		private static bool AllMemberPartyInThisLocation(PartyModel partyModel)
		{
			return false;
		}

		private static bool IsVehicleOnOtherLocation(GlobalModel globalModel, IPlotVehicleModel plotVehicleModel, PlayerEntityModel player)
		{
			return false;
		}

		private static bool HasTrunkLoot(IPlotVehicleModel plotVehicleModel, PlayerBattleModel playerBattleModel)
		{
			return false;
		}

		private static bool HasAnyCarUpgrades(IPlotVehicleModel plotVehicleModel, PlayerBattleModel playerBattleModel)
		{
			return false;
		}

		private static bool HasFallingUpgrades(IBattleEntitiesModel battleEntitiesModel, VehicleOwnersModel vehicleOwnersModel, IPlotVehicleModel plotVehicleModel, CarSlotDescription newCar)
		{
			return false;
		}

		private static bool CalculateTrunkModules(CarUpgradesSlotsModel upgradesSlotsModel, out int trunkCargoUpgradesCount, out int trunkInventoryUpgradesCount)
		{
			trunkCargoUpgradesCount = default(int);
			trunkInventoryUpgradesCount = default(int);
			return false;
		}

		public static void TryShowAttention(BattleCharacterModel serverModel, ModalDialogModel modalDialogModel, InputActions inputActions, NotificationKeys notificationKeys, GlobalLocalizationKeys globalLocalizationKeys, Action onOkClickAction, IInteractEntityModel interactEntityModel, VehicleTypeDescription vehicleTypeDescription)
		{
		}

		private static void OpenDialog(LocalizedString localizedHeader, Text localizedDescription, Action onOkClickAction, ModalDialogModel modalDialogModel, InputActions inputActions, BattleCharacterModel battleCharacterModel, IInteractEntityModel interactEntityModel, GlobalLocalizationKeys globalLocalizationKeys)
		{
		}

		private static bool IsCarGaragesSpawned(PlotModel plotModel, ReadOnly.Dictionary<int, PlotCarGarageModel> carGarages)
		{
			return false;
		}

		private static bool IsPlotCarGaragesSpawned(int carGarageId, ReadOnly.Dictionary<int, PlotCarGarageModel> carGarages)
		{
			return false;
		}

		public static bool IsVehicleInsideBase(int vehicleId, IPlotVehicleModel plotVehicleModel, WorldEntitiesModel worldEntitiesModel)
		{
			return false;
		}

		private static bool IsVehicleInsideBase(int vehicleId, PlotModel plotModel, WorldEntitiesModel worldEntitiesModel)
		{
			return false;
		}

		private static bool IsVehicleInsideBase(PlotModel plotModel, BattleModel battleModel, PlayerEntityModel player)
		{
			return false;
		}

		private static bool IsVehicleInsideBase(PlayerEntityModel player, VehicleOwnersModel vehicleOwnersModel, IPlotVehicleModel plotVehicleModel, IBattleEntitiesModel battleEntitiesModel)
		{
			return false;
		}
	}
}
