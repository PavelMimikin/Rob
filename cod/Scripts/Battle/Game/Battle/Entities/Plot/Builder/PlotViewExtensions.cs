using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Battle.CustomizationInteraction;
using Game.Battle.EntityModel.Mailbox;
using Game.Battle.EntityModel.Plot;
using Game.Battle.EntityModel.Plot.Builder;
using Game.Battle.EntityModel.Plot.PlanningBoard;
using Game.Battle.EntityModel.VehicleBench;
using Game.Battle.Map;
using Game.Global;
using Game.Global.Localization;
using Game.Targets;
using Models.Models.DefenseBlock;
using Models.Models.Plot;
using Models.References;
using Models.References.Location.LocationTraders;
using Models.References.Plot;
using Network.Connection;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Plot.Builder
{
	public static class PlotViewExtensions
	{
		public static void RegisterArchitectTableBuilderPanelView(LocationPlotBuilderPanelView builderPanelView, ITargetSubsystem targetSubsystem, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, int plotId, int architectTableEntityId, LocalizedString hintHeader, IRegisterDisposable registerDisposable)
		{
		}

		public static void RegisterBuilderPanelView(LocationPlotBuilderPanelView builderPanelView, ITargetSubsystem targetSubsystem, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, int entityId, int furnitureEntityId, LocalizedString hintHeader, MapMarkerType mapMarkerType, CodexDescription codexPage, IRegisterDisposable registerDisposable, List<IUpdater> updaters, bool addFirstLookMarker)
		{
		}

		public static void RegisterLaptopView(LaptopView view, ITargetSubsystem targetSubsystem, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, LocationNpcDescription laptop, IRegisterDisposable registerDisposable)
		{
		}

		public static void RegisterPlanningBoardView(LocationPlanningBoardView view, ITargetSubsystem targetSubsystem, GlobalModel globalModel, BattleModel battleModel, LocalizationKeys localizationKeys, BattleScreenContent battleScreenContent, int plotEntityId, int planningBoardEntityId, IRegisterDisposable registerDisposable)
		{
		}

		public static void RegisterMailboxView(LocationMailboxView view, ITargetSubsystem targetSubsystem, GlobalModel globalModel, BattleModel battleModel, LocalizationKeys localizationKeys, BattleScreenContent battleScreenContent, int plotEntityId, IRegisterDisposable registerDisposable, List<IUpdater> updaters)
		{
		}

		public static void RegisterCustomizationInteractionView(CustomizationInteractionView view, ITargetSubsystem targetSubsystem, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, LocationNpcDescription locationNpc, IRegisterDisposable registerDisposable)
		{
		}

		public static void RegisterCarBenchesView(CarBenchView carView, ITargetSubsystem targetSubsystem, GlobalModel globalModel, BattleModel battleModel, GlobalLocalizationKeys globalLocalizationKeys, LocalizationKeys localizationKeys, BattleScreenContent battleScreenContent, PlotModel plotModel, LocationGarageDescription<PlotCarSlotDescription> description, InputActions inputActions, IRoomConnection battleRoomConnection, IRegisterDisposable registerDisposable, List<IUpdater> updaters, bool addFirstLookMarker)
		{
		}

		public static void RegisterHelicopterBenchesView(HelicopterBenchView helicopterView, ITargetSubsystem targetSubsystem, GlobalModel globalModel, BattleModel battleModel, GlobalLocalizationKeys globalLocalizationKeys, LocalizationKeys localizationKeys, BattleScreenContent battleScreenContent, PlotModel plotModel, int plotEntityId, LocationGarageDescription<PlotHelicopterSlotDescription> description, InputActions inputActions, IRoomConnection battleRoomConnection, IRegisterDisposable registerDisposable, List<IUpdater> updaters, bool addFirstLookMarker)
		{
		}

		public static void RegisterDefenseBlockView(int privateDefenseBlockId, int publicDefenseBlockId, PlotDefenseBlockView view, DefenseBlockPublicModel publicDefenseBlock, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent content, ITargetSubsystem targetSubsystem, IRegisterDisposable disposable, List<IUpdater> updaters, bool addFirstLookMarker, ITargetObject targetObject)
		{
		}

		public static void TryAddFirstLookMarker(BattleModel battleModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable, Vector3 position, HashSet<Collider> colliders, List<IUpdater> updaters, bool addFirstLookMarker)
		{
		}
	}
}
