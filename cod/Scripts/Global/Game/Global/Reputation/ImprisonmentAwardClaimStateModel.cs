using Models.References.GlobalProgression;

namespace Game.Global.Reputation
{
	public class ImprisonmentAwardClaimStateModel
	{
		private enum ImprisonmentAwardClaimState
		{
			None = 0,
			Pending = 1,
			Confirmed = 2,
			Failed = 3
		}

		private ImprisonmentAwardClaimState _state;

		private int _sessionId;

		public bool IsPending
		{
			get
			{
				return false;
			}
		}

		public bool IsFailed
		{
			get
			{
				return false;
			}
		}

		public bool IsConfirmed
		{
			get
			{
				return false;
			}
		}

		public ImprisonmentAwardItemDescription AwardItemDescription { get; private set; }

		public int Begin(ImprisonmentAwardItemDescription awardItemDescription)
		{
			return 0;
		}

		public bool Complete(int sessionId, bool isSuccess)
		{
			return false;
		}

		public void Reset()
		{
		}
	}
}
