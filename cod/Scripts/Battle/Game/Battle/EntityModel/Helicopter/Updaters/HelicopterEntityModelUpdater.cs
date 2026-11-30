using System;
using System.Collections.Generic;
using ClientCore.Time;
using Core;
using Core.Updater;
using Game.Battle.EntityModel.Helicopter.Models;

namespace Game.Battle.EntityModel.Helicopter.Updaters
{
	public class HelicopterEntityModelUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public HelicopterEntityModelUpdater(HelicopterEntityModel entityModel, HelicopterViewDescriptions viewDescriptions, TimeModel time, HashSet<ValueTuple<LODRule, LODUpdater>> lodControllerModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
