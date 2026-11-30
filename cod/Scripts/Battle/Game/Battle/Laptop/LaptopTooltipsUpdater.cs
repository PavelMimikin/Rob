using Core;
using Core.Pool;
using Core.Updater;
using Game.Global.TooltipMini;

namespace Game.Battle.Laptop
{
	public class LaptopTooltipsUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public LaptopTooltipsUpdater(TooltipMiniModel tooltipMiniModel, LaptopDialogView dialogView, LaptopDialogModel dialogModel, LaptopViewDescriptions laptopViewDescriptions, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
