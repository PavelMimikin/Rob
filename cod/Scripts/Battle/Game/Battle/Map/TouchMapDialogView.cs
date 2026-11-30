using UI;
using UnityEngine;

namespace Game.Battle.Map
{
	public class TouchMapDialogView : MapDialogView
	{
		[field: SerializeField]
		public SliderView ZoomSlider { get; private set; }
	}
}
