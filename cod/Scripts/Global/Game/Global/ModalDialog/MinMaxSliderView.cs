using UI;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace Game.Global.ModalDialog
{
	public class MinMaxSliderView : SliderView
	{
		[SerializeField]
		private LocalizeStringEvent _minLabel;

		[SerializeField]
		private LocalizeStringEvent _maxLabel;

		public void SetDescriptions(IText minLabel, IText maxLabel)
		{
		}

		public void SetMinMaxValues(float min, float max)
		{
		}
	}
}
