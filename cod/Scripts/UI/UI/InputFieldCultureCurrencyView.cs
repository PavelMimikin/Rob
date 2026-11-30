using System.Globalization;
using TMPro;
using UnityEngine;

namespace UI
{
	public class InputFieldCultureCurrencyView : MonoBehaviour
	{
		private const string _numberFormat = "N0";

		private int _newCaretPosition;

		private int _lastAnchorPosition;

		private int _lastFocusPosition;

		private int _caretPositionBeforeEdit;

		private bool _wasFocused;

		[SerializeField]
		private TMP_InputField _inputField;

		private static CultureInfo _currencyCulture;

		public int Value { get; private set; }

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void LateUpdate()
		{
		}

		private void OnValueChanged(string newValue)
		{
		}

		private bool IsGroupSeparatorDeleted(string text, out int separatorPosition)
		{
			separatorPosition = default(int);
			return false;
		}

		private int GetDeletedDigitIndex(string text, int separatorPosition)
		{
			return 0;
		}

		private void DeleteDigit(string text, int digitIndex)
		{
		}

		public void SetValue(int value)
		{
		}

		public string GetValueFormated(int value)
		{
			return null;
		}

		public void UpdateCaretPosition()
		{
		}

		private void SnapSelectionOffGroupSeparator(int anchorPosition, int focusPosition)
		{
		}

		private void SnapCaretOffGroupSeparator(int position)
		{
		}

		private int SnapPositionOffGroupSeparator(int position, int previousPosition)
		{
			return 0;
		}

		private static bool IsDigit(char symbol)
		{
			return false;
		}

		private static bool IsGroupSeparator(string text, int index)
		{
			return false;
		}

		private static bool IsPositionAfterGroupSeparator(string text, int position)
		{
			return false;
		}

		private static int GetDigitsValue(string text, int skipDigitIndex = -1)
		{
			return 0;
		}

		private static int GetDigitsCount(string text, int beforePosition)
		{
			return 0;
		}

		private static int GetPositionAfterDigits(string text, int digitsCount)
		{
			return 0;
		}

		private static NumberFormatInfo GetNumberFormatInfo()
		{
			return null;
		}
	}
}
