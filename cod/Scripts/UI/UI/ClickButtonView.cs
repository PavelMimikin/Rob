using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace UI
{
	public class ClickButtonView : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		[SerializeField]
		private Button _button;

		[SerializeField]
		private LocalizeStringEvent _localize;

		private bool _isHover;

		public bool IsClicked { get; protected set; }

		public bool IsInteractable
		{
			get
			{
				return false;
			}
		}

		private void OnButtonClicked()
		{
		}

		private void LateUpdate()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void SetInteractable(bool isInteractable, bool instantly = false)
		{
		}

		public void SetEnabled(bool isEnabled)
		{
		}

		public void SetLocalize(LocalizedString localizedString)
		{
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		public void OnPointerExit(PointerEventData eventData)
		{
		}
	}
}
