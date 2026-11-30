using Core.Updater;
using Framework.Core.Now;
using Game.Global.SkinCenter.UI.Models;

namespace Game.Global.SkinCenter.UI.ModelUpdaters.ShopPacks
{
	public class SkinCenterShopPacksTimerModelUpdater : IUpdater
	{
		private readonly SkinCenterShopPacksModel _skinCenterShopPacksModel;

		private readonly INow _now;

		private long _nearestEndTs;

		private bool _hasLoadedData;

		public SkinCenterShopPacksTimerModelUpdater(SkinCenterShopPacksModel skinCenterShopPacksModel, INow now)
		{
		}

		public void Update()
		{
		}

		private long GetNearestEndTs()
		{
			return 0L;
		}
	}
}
