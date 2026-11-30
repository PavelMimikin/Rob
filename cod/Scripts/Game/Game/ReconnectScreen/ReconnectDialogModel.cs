using Game.Shared.Models.Screens;
using UnityEngine.Localization;

namespace Game.ReconnectScreen
{
	public class ReconnectDialogModel : ScreenModel
	{
		public LocalizedString Description { get; private set; }

		public void Open(LocalizedString description)
		{
		}
	}
}
