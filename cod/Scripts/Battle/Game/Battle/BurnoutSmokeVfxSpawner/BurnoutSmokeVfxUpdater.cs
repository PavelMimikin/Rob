using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core;
using Core.Updater;
using Game.Battle.Cars;
using Game.Battle.Entities.Car.Models;

namespace Game.Battle.BurnoutSmokeVfxSpawner
{
	public class BurnoutSmokeVfxUpdater : IUpdater
	{
		private readonly BurnoutSmokeVfxModel _burnoutSmokeVfxModel;

		[TupleElementNames(new string[] { "carWheelClientData", "vfx" })]
		private readonly HashSet<ValueTuple<CarWheelClientData, BurnoutSmokeVfx>> _currentVfxes;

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
}
