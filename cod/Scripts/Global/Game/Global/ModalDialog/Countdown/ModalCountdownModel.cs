namespace Game.Global.ModalDialog.Countdown
{
	public class ModalCountdownModel
	{
		public bool IsModelActive { get; private set; }

		public long TimeLeft { get; private set; }

		public ModalCountdownState State { get; private set; }

		public void Set(long timeLeft, ModalCountdownState state)
		{
		}

		public void SetTimeLeft(long timeLeft)
		{
		}

		public void SetState(ModalCountdownState state)
		{
		}

		public void Clear()
		{
		}
	}
}
