using System;
using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Common;
using Game.Global;
using Game.Shared.Models;
using Inputs;
using Models.Models.DefenseBlock;
using Models.Models.InteractRaycast;
using UnityEngine;

namespace Game.Battle.Builder
{
	public class BuilderDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private BattleScreenContent _battleScreenContent;

		private GlobalUISoundModel _globalUISoundModel;

		private BattleUISoundModel _battleUISoundModel;

		private GlobalModel _globalModel;

		private IDisposable _disposableContent;

		private IDisposable _defenseDurabilityContent;

		public BuilderDialogUpdater Init(CurrentInventoryModel.Builder currentInventoryModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform canvasParent, DeviceModel deviceModel, List<IUpdater> mainInputUpdaters, BattleModel battleModel, GlobalModel globalModel, InteractRaycastModel interactRaycastModel, IRegisterDisposable registerDisposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		private void PlayOpen(int entityId, BattleModel battleModel)
		{
		}

		private BuilderSlotsModel CreateBuilderSlotsModel(int privateModelEntityId, BattleModel battleModel)
		{
			return null;
		}

		private int GetFirstSlotEntityId(BuilderSlotsModel builderSlotsModel)
		{
			return 0;
		}

		private bool TryGetResetByRaidLock(int privateModelEntityId, BattleModel battleModel, out DefenseBlockPublicModel defenseBlockPublicModel)
		{
			defenseBlockPublicModel = null;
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
