using Content.Disposable;
using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.Cargo;
using Game.Common;
using Game.Global;
using Game.Global.Localization;
using Game.Targets;
using Models.Models.CargoExchangeWorkbench;
using Models.Models.CargoExchangeWorkbenchSlot;
using Models.Models.InteractRaycast;
using Models.References.Cargo;
using UnityEngine;

namespace Game.Battle.SettlementBuilder.Slot
{
	public class CargoExchangeWorkbenchSlotUpdater : UpdaterPoolItem, IUpdater
	{
		private int _cargoExchangeWorkbenchEntityId;

		private CargoExchangeWorkbenchSlotModel _cargoExchangeWorkbenchSlotModel;

		private CargoExchangeWorkbenchModel _cargoExchangeWorkbenchModel;

		private GlobalLocalizationKeys _localizationKeys;

		private GlobalModel _globalModel;

		private BattleModel _battleModel;

		private GlobalScreenContent _globalScreenContent;

		private BattleScreenContent _battleScreenContent;

		private Transform _parent;

		private ITargetSubsystem _targetSubsystem;

		private InputActions _inputActions;

		private INow _now;

		private ScopesLoadingModel _scopesLoadingModel;

		private InteractRaycastModel _interactRaycastModel;

		private UpdaterPool _updaterPool;

		private IUpdater _updater;

		private IRegisterDisposable _registerDisposable;

		private CargoDescription _cargo;

		private CargoViewDescription _cargoViewDescription;

		private bool _isInitialized;

		private IDisposableContent<CargoSlotView> _slotContent;

		private IDisposableContent<CargoView> _content;

		public CargoExchangeWorkbenchSlotUpdater Init(int cargoExchangeWorkbenchEntityId, GlobalModel globalModel, BattleModel battleModel, CargoExchangeWorkbenchSlotModel cargoExchangeWorkbenchSlotModel, CargoExchangeWorkbenchModel cargoExchangeWorkbenchModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, GlobalLocalizationKeys localizationKeys, Transform parent, ITargetSubsystem targetSubsystem, InputActions inputActions, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool)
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

		private void DestroyCargo()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
