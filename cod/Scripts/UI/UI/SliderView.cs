using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Utils.UiState;

namespace UI
{
	public class SliderView : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
	{
		public Action<float> ValueChanged;

		[SerializeField]
		private Slider _slider;

		[SerializeField]
		private TextMeshProUGUI _text;

		[SerializeField]
		private StateGroup _interactableStateGroup;

		private string _format;

		public float Value
		{
			get
			{
				return 0f;
			}
		}

		public bool IsTouch { get; private set; }

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnValueChanged(float value)
		{
		}

		private void TrySetText(float value)
		{
		}

		public void SetValue(float value)
		{
		}

		public void SetMaxValue(float value)
		{
		}

		public void SetMinValue(float value)
		{
		}

		public void SetFormat(string format)
		{
		}

		public void SetInteractable(bool isInteractable)
		{
		}

		public void OnPointerDown(PointerEventData eventData)
		{
		}

		public void OnPointerUp(PointerEventData eventData)
		{
		}

		private void OnDisable()
		{
		}
	}
}
