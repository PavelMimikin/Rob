using UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.Global.ModalDialog
{
	public class SliderView : MonoBehaviour
	{
		[SerializeField]
		protected Slider _slider;

		[SerializeField]
		public PointerHoverButtonView ButtonSlider;

		private UnityAction<float> _onValueChangedUnityAction;

		private int _min;

		private int _max;

		public Slider Slider
		{
			get
			{
				return null;
			}
		}

		public int SliderValue
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public void SetSliderValues(int min, int max, int value)
		{
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnValueChangedHandler(float sliderValue)
		{
		}
	}
}
