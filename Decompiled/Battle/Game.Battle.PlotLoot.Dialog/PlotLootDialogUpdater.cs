using System;
using System.Collections.Generic;
using ClientCore.DataModel;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Common;
using Game.Global;
using UnityEngine;

namespace Game.Battle.PlotLoot.Dialog;

public class PlotLootDialogUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters;

	private IDisposable _viewContent;

	private BattleModel _battleModel;

	private CurrentInventoryModel.PlotLoot _currentInventoryModel;

	public PlotLootDialogUpdater Init(CurrentInventoryModel.PlotLoot currentInventoryModel, GlobalModel globalModel, BattleModel battleModel, PlotLootDialogModel dialogModel, IDataModel inventoryDataModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, List<IUpdater> mainInputUpdaters, Transform dialogContainer, InputActions inputActions, (string clan, string nickname) owner, long removeTs, Camera uiCamera, IRegisterDisposable registerDisposable)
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
