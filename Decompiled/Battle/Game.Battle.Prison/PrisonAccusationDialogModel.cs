using Game.Shared.Models.Screens;

namespace Game.Battle.Prison;

public class PrisonAccusationDialogModel : ScreenModel
{
	public enum AccusationStep
	{
		None,
		RunAwayOrSurrender,
		Surrender,
		Accusation,
		Deviation,
		BlackScreenToImprisonment,
		Imprisonment,
		Done
	}

	public bool IsActive;

	public int LastImprisonmentYears;

	public AccusationStep Step;

	public bool IsOpened { get; private set; }

	public void OpenAfterConfiscation()
	{
	}

	public void OpenSelfSurrender()
	{
	}

	public void Close()
	{
	}
}
