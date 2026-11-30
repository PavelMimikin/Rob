using System.Runtime.CompilerServices;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.UI.Carousel;
using Models.References.ShopPack;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.MainMenu.ShopPacks
{
	public class MainMenuShopPackCarouselItem : ICarouselItem
	{
		[CompilerGenerated]
		private readonly ShopPackDescription _003CPack_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Sprite _003CImage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocalizedString _003CTitle_003Ek__BackingField;

		public ShopPackDescription Pack
		{
			[CompilerGenerated]
			get
			{
				return _003CPack_003Ek__BackingField;
			}
		}

		public Sprite Image
		{
			[CompilerGenerated]
			get
			{
				return _003CImage_003Ek__BackingField;
			}
		}

		public LocalizedString Title
		{
			[CompilerGenerated]
			get
			{
				return _003CTitle_003Ek__BackingField;
			}
		}

		public MainMenuShopPackCarouselItem(ShopPackDescription pack, SkinCenterShopPacksViewDescription viewDescription)
		{
		}
	}
}
