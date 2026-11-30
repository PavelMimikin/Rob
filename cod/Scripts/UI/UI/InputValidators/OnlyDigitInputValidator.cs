using UnityEngine;

namespace UI.InputValidators
{
	[CreateAssetMenu(fileName = "OnlyDigitInputValidator", menuName = "ScriptableObjects/InputValidation/OnlyDigitInputValidator")]
	public class OnlyDigitInputValidator : TextValidator
	{
		public override char Validate(ref string text, ref int pos, char ch)
		{
			return '\0';
		}
	}
}
