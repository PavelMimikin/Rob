using System.Collections.Generic;
using Content.Disposable;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Battle.Inventory.RestrictedCells;
using Game.Battle.Trunk.Cargo;
using Game.Global;
using Models.Models.BattleCharacter;
using Models.Models.InteractRaycast;
using Models.Models.Realm;
using Models.References.CargoChargeWorkbench;
using UnityEngine;

namespace Game.Battle.Entities.Shelving
{
	public class ShelvingInventoryDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private ShelvingsOpenModel _shelvingsOpenModel;

		private SelectedCargoModel _selectedCargoModel;

		private IDisposableContent<CargoCollectionDialogView> _disposableContent;

		private int _entityId;

		private RealmVersion _realmVersion;

		public ShelvingInventoryDialogUpdater Init(CurrentInventoryModel.Shelving currentInventoryModel, GlobalModel globalModel, BattleModel battleModel, List<IUpdater> mainInputUpdaters, BattleScreenContent battleScreenContent, Transform canvasParent, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		private void InitDisableRestrictedCellsModel(BattleCharacterModel battleCharacterModel, RestrictedCellsModel restrictedCellsModel)
		{
		}

		private bool HasAnyRewardBonus(CargoChargeWorkbenchTypeDescription workbenchType)
		{
			return false;
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
