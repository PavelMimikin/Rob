using UI;
using UnityEngine;

namespace Game.Global.Localization
{
	[CreateAssetMenu(fileName = "ModalDialogLocalization", menuName = "ScriptableObjects/Localizations/ModalDialogLocalization")]
	public class ModalDialogLocalization : ScriptableObject
	{
		[field: Header("Input Field")]
		[field: SerializeField]
		public Text NicknameInputField { get; private set; }

		[field: SerializeField]
		public Text ClanInviteInputField { get; private set; }
	}
}
