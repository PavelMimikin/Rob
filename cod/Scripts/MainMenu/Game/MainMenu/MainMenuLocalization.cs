using UI;
using UnityEngine;

namespace Game.MainMenu
{
	public class MainMenuLocalization : ScriptableObject
	{
		[field: SerializeField]
		public Text EarlyAccessDialogTitle { get; private set; }

		[field: SerializeField]
		public Text EarlyAccessDialogDescription { get; private set; }

		[field: SerializeField]
		public Text EditNicknameTitle { get; private set; }

		[field: SerializeField]
		public Text UnableToEditNicknameBecauseYouAreInRegion { get; private set; }
	}
}
