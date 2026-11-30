using System.Collections.Generic;
using Core.Updater;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.UI.Carousel;
using Models.Models.ShopPacks;
using Models.References.ShopPack;

namespace Game.MainMenu.ShopPacks
{
	public class MainMenuShopPacksWidgetModelUpdater : IUpdater
	{
		private readonly SkinCenterShopPacksModel _shopPacksModel;

		private readonly CarouselModel<MainMenuShopPackCarouselItem> _carouselModel;

		private readonly SkinCenterShopPacksViewDescriptions _viewDescriptions;

		private readonly ShopPackOwnershipModel _shopPackOwnership;

		private readonly List<ShopPackDescription> _storefrontPacks;

		private readonly List<ShopPackDescription> _packs;

		private readonly Dictionary<ShopPackDescription, MainMenuShopPackCarouselItem> _reusedItems;

		private bool _isLoading;

		private int _loadVersion;

		public MainMenuShopPacksWidgetModelUpdater(SkinCenterShopPacksModel shopPacksModel, ShopPackOwnershipModel shopPackOwnership, CarouselModel<MainMenuShopPackCarouselItem> carouselModel, SkinCenterShopPacksViewDescriptions viewDescriptions)
		{
		}

		public void Update()
		{
		}

		private bool IsInPacksOrder()
		{
			return false;
		}

		private void RebuildInPacksOrder()
		{
		}

		private MainMenuShopPackCarouselItem FindReusedItem(ShopPackDescription pack)
		{
			return null;
		}

		private void CollectAvailablePacks()
		{
		}

		private void CollectStorefrontPacks()
		{
		}

		private void AddStorefrontPacks(bool isPurchased)
		{
		}

		private void RemoveGoneItems()
		{
		}

		private void AddNewItems()
		{
		}

		private bool HasItem(ShopPackDescription pack)
		{
			return false;
		}
	}
}
