using Game.Shared.Models.Screens;
using UnityEngine.Localization;

namespace Game.Battle
{
	public class ProlongedInteractionDialogModel : ScreenModel
	{
		public float Progress { get; set; }

		public LocalizedString Label { get; set; }
	}
}
