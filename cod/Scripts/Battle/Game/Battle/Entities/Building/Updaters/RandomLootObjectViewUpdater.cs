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
using Models.Prediction.BattleInput;
using Models.References.Input;
using Models.References.LootObject;

namespace Game.Battle.Entities.Building.Updaters
{
	public class RandomLootObjectViewUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private readonly List<IStoppedUpdater> _updaters;

		private RandomLootObjectModel _randomLootObjectModel;

		private LocationScreenViewModel _locationScreenViewModel;

		private ITargetSubsystem _targetSubsystem;

		private BattleInputModel _battleInputModel;

		private PersonalNotificationModel _personalNotificationModel;

		private UseEntityCommandDescription _useEntityCommandDescription;

		private GlobalUISoundModel _uiSoundModel;

		private BattleModel _battleModel;

		private GlobalScreenContent _globalScreenContent;

		private BattleScreenContent _battleScreenContent;

		private ScopesLoadingModel _scopesLoadingModel;

		private UpdaterPool _updaterPool;

		private RegisterDisposable _registerDisposable;

		private string _id;

		private LootObjectItemDescription _item;

		private LootObjectViewDescription _viewDescription;

		private bool _isCreated;

		private TargetObjectView _currentTargetObjectView;

		private IDisposableContent<LootObjectView> _currentViewContent;

		private Action _disposeLootObjectContent;

		public RandomLootObjectViewUpdater Init(RandomLootObjectModel randomLootObjectModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, PersonalNotificationModel personalNotificationModel, UseEntityCommandDescription useEntityCommandDescription, GlobalUISoundModel uiSoundModel, ScopesLoadingModel scopesLoadingModel, UpdaterPool updaterPool)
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

		private void UpdateItem()
		{
		}

		private void CreateLootObject(LootObjectItemDescription lootObjectItemDescription)
		{
		}

		private void DisposeLootObjectContent()
		{
		}

		protected override void OnUpdate()
		{
		}

		public void Stop()
		{
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}
