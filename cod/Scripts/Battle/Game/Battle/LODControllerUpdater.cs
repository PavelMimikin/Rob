using System;
using System.Collections.Generic;
using Core.Updater;

namespace Game.Battle
{
	public class LODControllerUpdater : IUpdater
	{
		private readonly HashSet<ValueTuple<LODRule, LODUpdater>> _controllerModel;

		public LODControllerUpdater(HashSet<ValueTuple<LODRule, LODUpdater>> controllerModel)
		{
		}

		public void Update()
		{
		}
	}
}
