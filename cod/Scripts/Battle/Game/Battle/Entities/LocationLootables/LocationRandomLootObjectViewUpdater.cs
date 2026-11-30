using System;
using System.Collections.Generic;
using Content.Disposable;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Building.Views;
using Game.Battle.LootObject;
using Game.Battle.Target;
using Game.Common;
using Game.Global;
using Game.Locations;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.LootObjectModel.Random;
using Models.References.Input;
using Models.References.LootObject;

namespace Game.Battle.Entities.LocationLootables
{
	public class LocationRandomLootObjectViewUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private readonly List<IStoppedUpdater> _updaters;

		private string _id;

		private LootObjectItemDescription _item;

		private LootObjectViewDescription _viewDescription;

		private bool _isCreated;

		private RandomLootObjectModel _randomLootObjectModel;

		private LocationScreenViewModel _locationScreenViewModel;

		private ITargetSubsystem _targetSubsystem;

		private PersonalNotificationModel _personalNotificationModel;

		private UseEntityCommandDescription _useEntityCommandDescription;

		private GlobalUISoundModel _uiSoundModel;

		private BattleModel _battleModel;

		private GlobalScreenContent _globalScreenContent;

		private BattleScreenContent _battleScreenContent;

		private ScopesLoadingModel _scopesLoadingModel;

		private UpdaterPool _updaterPool;

		private TargetObjectView _currentTargetObjectView;

		private IDisposableContent<LootObjectView> _currentViewContent;

		private Action _disposeLootObjectContent;

		private RegisterDisposable _registerDisposable;

		public LocationRandomLootObjectViewUpdater Init(RandomLootObjectModel randomLootObjectModel, LocationScreenViewModel locationScreenViewModel, ITargetSubsystem targetSubsystem, PersonalNotificationModel personalNotificationModel, UseEntityCommandDescription useEntityCommandDescription, GlobalUISoundModel uiSoundModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ScopesLoadingModel scopesLoadingModel, UpdaterPool updaterPool)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		private void DisposeLootObject()
		{
		}

		private void ReleaseView()
		{
		}

		protected override void OnUpdate()
		{
		}

		public void Stop()
		{
		}

		private void UpdateItem()
		{
		}

		private void CreateLootObject(LootObjectItemDescription lootObjectItemDescription)
		{
		}

		private void DisposeLootObjectContent()
		{
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}
