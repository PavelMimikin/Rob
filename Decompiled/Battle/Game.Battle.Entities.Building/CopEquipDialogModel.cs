using Game.Shared.Models.Screens;

namespace Game.Battle.Entities.Building;

public class CopEquipDialogModel : ScreenModel
{
	public enum Mode
	{
		ChangePreset,
		BecomeCop,
		Death
	}

	public Mode DialogMode { get; private set; }

	public void Open(Mode mode)
	{
	}
}
