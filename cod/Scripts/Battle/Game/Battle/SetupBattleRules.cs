using System.Collections.Generic;
using ClientCore.DataModels;
using Core;
using Core.Updater;
using Game.Battle.Entities.Npc;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Common;
using Game.Global;
using Game.Global.Chat;
using Game.Locations;
using Game.Locations.RandomStaticGeometry;
using Game.Targets;
using Models.Models.InteractRaycast;
using Models.References;
using Models.References.Location;
using Network.Connection;

namespace Game.Battle
{
	public static class SetupBattleRules
	{
		public static void RegisterLocationLaptop(GlobalModel globalModel, BattleModel battleModel, BattleNoneBuildingNpcsModel npcsModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable)
		{
		}

		public static void RegisterLocationLaunderers(GlobalModel globalModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable)
		{
		}

		public static void RegisterLocationHubTrader(GlobalModel globalModel, BattleModel battleModel, BattleNoneBuildingNpcsModel npcsModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, List<IUpdater> battleEntitiesViewUpdatersList, IRoomConnection roomConnectionBattle, IRegisterDisposable registerDisposable)
		{
		}

		public static void RegisterBarterTraders(BattleModel battleModel, BattleModeDescription battleMode, GlobalModel globalModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable)
		{
		}

		public static void RegisterLocationBuyers(BattleModel battleModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public static void RegisterMapDistrictNames(BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, IRegisterDisposable registerDisposable)
		{
		}

		public static void RegisterMapBuildings(BattleModel battleModel, BattleModeDescription battleMode, LocationScreenViewModel locationScreenViewModel, BattleScreenContent content, List<IUpdater> buildingMarkerZoomLevelList, IRegisterDisposable registerDisposable)
		{
		}

		public static void SetupBattleChat(GlobalModel globalModel, IRegisterDisposable registerDisposable, GlobalScreenContent globalScreenContent, DataModels dataModels, BattleModel battleModel, LocationDescription location, out DataChatMessageSource source)
		{
			source = null;
		}

		public static void SetupPrisonChat(GlobalModel globalModel, IRegisterDisposable registerDisposable, GlobalScreenContent globalScreenContent, DataModels dataModels, BattleModel battleModel, out DataChatMessageSource source)
		{
			source = null;
		}

		public static void SetupCopJob(BattleModel battleModel, BattleModeDescription battleMode, GlobalModel globalModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, LocationScreenViewModel locationScreenViewModel, ITargetSubsystem targetSubsystem, InputActions inputActions, IRoomConnection roomConnections, InteractRaycastModel interactRaycastModel, IRegisterDisposable registerDisposable)
		{
		}

		public static void SetupClanBattleConquestObjects(BattleModel battleModel, BattleModeDescription battleMode, GlobalModel globalModel, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public static void SetupWaterZones(BattleModel battleModel)
		{
		}

		public static void SetupDamageZones(BattleModel battleModel)
		{
		}

		public static void SetupCustomInteractions(GlobalModel globalModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, IReadOnlyDictionary<int, BattleCharacterEntityView> characterEntityViews, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable)
		{
		}

		public static void SetupMailboxes(GlobalModel globalModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, List<IUpdater> battleEntitiesViewUpdatersList, IRegisterDisposable registerDisposable)
		{
		}

		public static void SetupCustomizationInteractions(GlobalModel globalModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable)
		{
		}

		public static void SetupRandomStaticGeometryIndexes(int[] groupItemIndexes, List<RandomStaticGeometryView> randomStaticGeometryViews)
		{
		}
	}
}
