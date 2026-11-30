using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Battle.Entities.Building.Views;
using Game.Battle.LootObject;
using Game.Global;
using Game.Locations;
using Models.Data;
using Models.Models.PhysicsScene;
using Models.References.Location;
using Models.References.LootObject;
using Models.RegularGrid;

namespace Game.Battle.Entities.Building.Updaters
{
	public class ClanBattleLootObjectUpdater : IUpdater
	{
		private const int _regularGridCellSize = 30;

		private const int _regularGridRadius = 45;

		private readonly LocationDescription _location;

		private readonly RandomLootObjectItemsData _randomLootObjectItems;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly ScopesLoadingModel _scopesLoadingModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly global::Models.RegularGrid.RegularGrid _regularGrid;

		private readonly Dictionary<int, IDisposableContent<LootObjectView>> _views;

		private readonly HashSet<int> _deactivatedIds;

		private readonly List<int> _foundIds;

		private readonly List<LootObjectViewDescription> _requestedViews;

		[TupleElementNames(new string[] { "Description", "ViewDescription" })]
		private readonly List<ValueTuple<RandomLootObjectDescription, LootObjectViewDescription>> _pendingViews;

		private int _id;

		private int _cellX;

		private int _cellY;

		private bool _isRandomLootObjectsInited;

		public ClanBattleLootObjectUpdater(LocationDescription location, RandomLootObjectItemsData randomLootObjectItems, PhysicsSceneModel physicsSceneModel, IBattleEntitiesModel battleEntitiesModel, BattleScreenContent battleScreenContent, LocationScreenViewModel locationScreenViewModel, ScopesLoadingModel scopesLoadingModel, IRegisterDisposable registerDisposable)
		{
		}

		public void InitRandomLootObjects()
		{
		}

		private void RequestRandomColliderView(RandomLootObjectDescription randomLootObjectDescription, LootObjectItemDescription lootObjectItemDescription)
		{
		}

		private void CreateLoadedRandomColliderViews()
		{
		}

		private void CreateRandomColliderView(RandomLootObjectDescription randomLootObjectDescription, LootObjectViewDescription lootObjectViewDescription)
		{
		}

		public void Update()
		{
		}
	}
}
