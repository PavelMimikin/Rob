using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Battle.Cars;
using Game.Battle.Entities.Car.Models;

namespace Game.Battle.BurnoutSmokeVfxSpawner;

public class BurnoutSmokeVfxUpdater : IUpdater
{
	private readonly BurnoutSmokeVfxModel _burnoutSmokeVfxModel;

	private readonly HashSet<(CarWheelClientData carWheelClientData, BurnoutSmokeVfx vfx)> _currentVfxes;

	public BurnoutSmokeVfxUpdater(BurnoutSmokeVfxModel burnoutSmokeVfxModel, IRegisterDisposable registerDisposable)
	{
	}

	public void Update()
	{
	}

	private void Dispose()
	{
	}
}
