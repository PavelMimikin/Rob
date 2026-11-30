using Game.Shared.Models.Screens;

namespace Game.Battle.Prison
{
	public class PrisonAccusationDialogModel : ScreenModel
	{
		public enum AccusationStep
		{
			None = 0,
			RunAwayOrSurrender = 1,
			Surrender = 2,
			Accusation = 3,
			Deviation = 4,
			BlackScreenToImprisonment = 5,
			Imprisonment = 6,
			Done = 7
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
}
