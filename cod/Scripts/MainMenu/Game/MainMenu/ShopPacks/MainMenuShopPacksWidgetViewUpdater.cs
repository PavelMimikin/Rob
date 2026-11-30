using Core.Updater;
using Framework.Core.Now;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.UI.Carousel;

namespace Game.MainMenu.ShopPacks
{
	public class MainMenuShopPacksWidgetViewUpdater : IUpdater
	{
		private readonly SkinCenterShopPacksModel _shopPacksModel;

		private readonly CarouselModel<MainMenuShopPackCarouselItem> _carouselModel;

		private readonly INow _now;

		private readonly MainMenuShopPacksWidgetView _view;

		private readonly SkinCenterShopPacksViewDescriptions _viewDescriptions;

		public MainMenuShopPacksWidgetViewUpdater(SkinCenterShopPacksModel shopPacksModel, CarouselModel<MainMenuShopPackCarouselItem> carouselModel, INow now, MainMenuShopPacksWidgetView view, SkinCenterShopPacksViewDescriptions viewDescriptions)
		{
		}

		public void Update()
		{
		}
	}
}
