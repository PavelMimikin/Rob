using UnityEngine;

namespace UI.InputValidators
{
	[CreateAssetMenu(fileName = "WhitespacesTrimInputValidator", menuName = "ScriptableObjects/InputValidation/WhitespacesTrimInputValidator")]
	public class WhitespacesTrimInputValidator : TextValidator
	{
		private void OnValidate()
		{
		}

		public override char Validate(ref string text, ref int pos, char ch)
		{
			return '\0';
		}

		private char Validate(ref string text, ref int pos, char ch, int limit)
		{
			return '\0';
		}

		private bool WhiteSpaceIsAllowedAtThisPosition(string text, int pos, char ch, int length)
		{
			return false;
		}
	}
}
