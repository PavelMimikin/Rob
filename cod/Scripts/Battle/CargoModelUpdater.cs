using System.Collections.Generic;
using ClientCore.DataTickModel;
using ClientCore.Time;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Cargo.Model;

public class CargoModelUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _noDataUpdaters;

	private readonly List<IUpdater> _dataUpdaters;

	private CargoClientModel _client;

	public CargoModelUpdater Init(CargoEntityModel entityModel, IDataTickModel dataTickModel, TimeModel time, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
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
