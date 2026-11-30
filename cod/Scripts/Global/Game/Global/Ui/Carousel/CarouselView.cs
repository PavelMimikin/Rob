using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace Game.Global.UI.Carousel
{
	public class CarouselView : MonoBehaviour
	{
		[SerializeField]
		private Image _image;

		[SerializeField]
		private Image _previousImage;

		[field: SerializeField]
		public TextLabel<LocalizedString> Title { get; private set; }

		[field: SerializeField]
		public RectTransform PageIndicatorsContainer { get; private set; }

		public void SetVisible(bool isVisible)
		{
		}

		public void SetImage(Sprite sprite)
		{
		}

		public void StartSwitch()
		{
		}

		public void SetSwitchProgress(float progress)
		{
		}

		private static void SetAlpha(Graphic graphic, float alpha)
		{
		}
	}
}
