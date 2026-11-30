using UI;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace Game.Global.ModalDialog
{
	public class TimeSliderView : MinMaxSliderView
	{
		[SerializeField]
		private LocalizeStringEvent _currentValueLabel;

		public void SetCurrentValueLabel(IText currentValue)
		{
		}
	}
}
