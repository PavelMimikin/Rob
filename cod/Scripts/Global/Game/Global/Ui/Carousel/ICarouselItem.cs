using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.UI.Carousel
{
	public interface ICarouselItem
	{
		Sprite Image { get; }

		LocalizedString Title { get; }
	}
}
