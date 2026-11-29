using Models.References.GlobalProgression;

namespace Game.Global.Reputation;

public class ImprisonmentAwardClaimStateModel
{
	private enum ImprisonmentAwardClaimState
	{
		None,
		Pending,
		Confirmed,
		Failed
	}

	private ImprisonmentAwardClaimState _state;

	private int _sessionId;

	public bool IsPending => false;

	public bool IsFailed => false;

	public bool IsConfirmed => false;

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
