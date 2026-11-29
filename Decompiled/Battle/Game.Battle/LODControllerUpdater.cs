using System.Collections.Generic;
using Core.Updater;

namespace Game.Battle;

public class LODControllerUpdater : IUpdater
{
	private readonly HashSet<(LODRule, LODUpdater)> _controllerModel;

	public LODControllerUpdater(HashSet<(LODRule, LODUpdater)> controllerModel)
	{
	}

	public void Update()
	{
	}
}
