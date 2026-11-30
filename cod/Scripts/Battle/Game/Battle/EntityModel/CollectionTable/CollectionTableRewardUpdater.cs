using Content.Disposable;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Cargo;
using Game.Global;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.CollectionTableModel;
using Models.Models.CollectionTableReward;
using Models.Models.CrouchStandUp;
using UnityEngine;

namespace Game.Battle.EntityModel.CollectionTable
{
	public class CollectionTableRewardUpdater : UpdaterPoolItem, IUpdater
	{
		private CollectionTableRewardModel _collectionRewardModel;

		private CrouchStandUpModel _crouchStandUpModel;

		private ITargetSubsystem _targetSubsystem;

		private BattleScreenContent _battleScreenContent;

		private Transform _cargoParent;

		private ICollectionTableModel _collectionModel;

		private GlobalUISoundModel _uiSoundModel;

		private PersonalNotificationModel _personalNotificationModel;

		private GlobalModel _globalModel;

		private BattleModel _battleModel;

		private IBattleEntitiesModel _battleEntitiesModel;

		private ScopesLoadingModel _scopesLoadingModel;

		private bool _hasCargo;

		private IRegisterDisposable _disposable;

		private CargoViewDescription _cargoViewDescription;

		private bool _isInitialized;

		private IDisposableContent<CargoSlotView> _slotContent;

		private IDisposableContent<CargoView> _content;

		public CollectionTableRewardUpdater Init(GlobalModel globalModel, BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, CollectionTableRewardModel collectionRewardModel, CrouchStandUpModel crouchStandUpModel, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, Transform cargoParent, ICollectionTableModel collectionModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void CreateCargo()
		{
		}

		private void DisposeCargo()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
