using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.UI.Carousel;
using Models.References.ShopPack;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.MainMenu.ShopPacks;

public class MainMenuShopPackCarouselItem : ICarouselItem
{
	public ShopPackDescription Pack { get; }

	public Sprite Image { get; }

	public LocalizedString Title { get; }

	public MainMenuShopPackCarouselItem(ShopPackDescription pack, SkinCenterShopPacksViewDescription viewDescription)
	{
	}
}
