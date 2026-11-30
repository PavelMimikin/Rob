using UnityEngine;

namespace UI.InputValidators
{
	[CreateAssetMenu(fileName = "NoWhitespacesTrimInputValidator", menuName = "ScriptableObjects/InputValidation/NoWhitespacesTrimInputValidator")]
	public class NoWhitespacesTrimInputValidator : TextValidator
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
	}
}
