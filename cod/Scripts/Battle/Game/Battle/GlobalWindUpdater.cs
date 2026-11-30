using Core.Updater;
using Framework.Core.Now;
using Utils.GlobalWind;

namespace Game.Battle
{
	public class GlobalWindUpdater : IUpdater
	{
		private readonly GlobalWindController _globalWindController;

		private readonly INow _now;

		public GlobalWindUpdater(GlobalWindController globalWindController, int seed, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
