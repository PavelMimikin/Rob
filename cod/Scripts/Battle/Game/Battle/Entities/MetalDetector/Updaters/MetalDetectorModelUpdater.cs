using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.MetalDetector.Models;

namespace Game.Battle.Entities.MetalDetector.Updaters
{
	public class MetalDetectorModelUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		private readonly MetalDetectorEntityModel _metalDetectorEntityModel;

		public MetalDetectorModelUpdater(MetalDetectorEntityModel metalDetectorEntityModel, ISetNow now)
		{
		}

		public void Update()
		{
		}
	}
}
