using UI;
using UnityEngine;

namespace Game.Global.Localization
{
	[CreateAssetMenu(fileName = "FieldValidationLocalization", menuName = "ScriptableObjects/Localizations/FieldValidationLocalization")]
	public class FieldValidationLocalization : ScriptableObject
	{
		[field: SerializeField]
		public Text<int>.ReadOnly FieldLengthValidation { get; private set; }

		[field: SerializeField]
		public Text FieldMustContainOnlyNumbersValidation { get; private set; }

		[field: SerializeField]
		public Text InviteRequestedValidation { get; private set; }

		[field: SerializeField]
		public Text CorrectValidation { get; private set; }

		[field: SerializeField]
		public Text BadNameValidation { get; private set; }
	}
}
