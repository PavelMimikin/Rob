using Game.Shared.Models.Screens;

namespace Game.Battle.Entities.Building
{
	public class CopEquipDialogModel : ScreenModel
	{
		public enum Mode
		{
			ChangePreset = 0,
			BecomeCop = 1,
			Death = 2
		}

		public Mode DialogMode { get; private set; }

		public void Open(Mode mode)
		{
		}
	}
}
