using Core;
using Core.Updater;
using Game.Battle.Entities.MetalDetector.Models;
using Game.Locations;

namespace Game.Battle.Entities.MetalDetector.Updaters
{
	public class MetalDetectorViewUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public MetalDetectorViewUpdater(MetalDetectorEntityModel entityModel, IRegisterDisposable registerDisposable, LocationScreenViewModel locationScreenViewModel)
		{
		}

		public void Update()
		{
		}
	}
}
