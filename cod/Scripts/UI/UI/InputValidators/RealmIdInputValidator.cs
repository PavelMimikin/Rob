using UnityEngine;

namespace UI.InputValidators
{
	[CreateAssetMenu(fileName = "RealmIdInputValidator", menuName = "ScriptableObjects/InputValidation/RealmIdInputValidator")]
	public class RealmIdInputValidator : TextValidator
	{
		public override char Validate(ref string text, ref int pos, char ch)
		{
			return '\0';
		}
	}
}
