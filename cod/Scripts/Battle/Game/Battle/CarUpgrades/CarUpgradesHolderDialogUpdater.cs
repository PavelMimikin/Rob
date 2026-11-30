using System;
using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Car.Models;
using Game.Battle.Inventory;
using Game.Common;
using Game.Global;
using Game.Global.SkinCenter.ViewDescriptions;
using Models.Models.CarUpgradesHolderModel;
using Models.Models.PlayerBattle;
using UnityEngine;

namespace Game.Battle.CarUpgrades
{
	public class CarUpgradesHolderDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private CarUpgradesHolderOpenModel _carUpgradesHolderOpenModel;

		private InventoryDialogModel _inventoryDialogModel;

		private PlayerBattleModel _playerBattleModel;

		private CarUpgradesHolderTypeDescription _holderType;

		private IDisposable _hoodUIDisposableContent;

		private bool _isHolderOpened;

		public CarUpgradesHolderDialogUpdater Init(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, IBattleEntitiesModel battleEntitiesModel, UpdaterPool updaterPool, int vehicleId, CarSkinViewDescriptions carSkinViewDescriptions, InventoryDialogModel inventoryDialogModel, List<IUpdater> mainInputUpdaters, Transform canvasParent, CarUpgradesHolderTypeDescription holderType, IRegisterDisposable registerDisposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
