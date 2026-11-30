using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.ModalDialog
{
	public class SliderInputFieldView : SliderView
	{
		[SerializeField]
		private InputFieldCultureCurrencyView _cultureCurrencyView;

		[SerializeField]
		private TextMeshProUGUI _minValueText;

		[SerializeField]
		private TextMeshProUGUI _maxValueText;

		[field: SerializeField]
		public InputFieldView InputField { get; private set; }

		public int Value
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public void SetMinMaxText(LocalizedString pattern, int min, int max, bool thousandsSeparator)
		{
		}

		public string GetValueFormated(int value)
		{
			return null;
		}
	}
}
