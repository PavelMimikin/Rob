using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace UI
{
	public class InputFieldView : MonoBehaviour
	{
		[SerializeField]
		private TMP_InputField _inputField;

		[SerializeField]
		private TMP_InputValidator _inputValidator;

		[SerializeField]
		private ScrollRect.ScrollbarVisibility _scrollbarVisibility;

		[SerializeField]
		private StateGroup _interactableStateGroup;

		private TMP_InputValidator _wasValidator;

		private TMP_InputField.CharacterValidation _wasValidation;

		private bool _isExternalValidatorSet;

		public string Text
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int CharacterLimit
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool IsFocused
		{
			get
			{
				return false;
			}
		}

		public bool IsSubmitTriggered { get; set; }

		public bool IsValueChangeTriggered { get; set; }

		public bool IsOnEditEndTriggered { get; set; }

		public TMP_InputField TMPInputField
		{
			get
			{
				return null;
			}
		}

		private void LateUpdate()
		{
		}

		private void OnEnable()
		{
		}

		public void SetValidator(TMP_InputValidator inputValidator, IRegisterDisposable disposable)
		{
		}

		private void UnsetValidator()
		{
		}

		public void SetInteractable(bool isInteractable)
		{
		}

		private void OnDisable()
		{
		}

		private void OnSubmit(string value)
		{
		}

		private void OnValueChanged(string value)
		{
		}

		private void OnEndEdit(string value)
		{
		}

		public void SetString(string value)
		{
		}

		public void Clear()
		{
		}

		private void UpdateScrollbarVisibility()
		{
		}

		private void SetVisibleScrollbar(bool visible)
		{
		}
	}
}
