using TMPro;
using UnityEngine;

namespace UI.InputValidators
{
	public abstract class TextValidator : TMP_InputValidator
	{
		protected const char InvalidChar = '\0';

		[field: SerializeField]
		public int CharactersLimit { get; set; }

		public void ManualValidate(ref string text)
		{
		}
	}
}
