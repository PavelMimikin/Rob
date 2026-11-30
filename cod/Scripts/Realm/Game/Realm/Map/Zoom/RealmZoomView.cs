using UI;
using UnityEngine;

namespace Game.Realm.Map.Zoom
{
	public class RealmZoomView : MonoBehaviour
	{
		[field: SerializeField]
		public RectTransform ZoomSlidersHandle { get; private set; }

		[field: SerializeField]
		public SliderView ZoomSlider { get; private set; }

		[field: SerializeField]
		public ClickButtonView ZoomInButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView ZoomOutButton { get; private set; }
	}
}
