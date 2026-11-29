using Framework.Replication.Data.Primitive;

namespace Models.Models.Knockdown;

public class KnockdownModel
{
	private readonly IPrimitiveData<long> _endTs;

	private readonly IPrimitiveData<bool> _isKnockedForward;

	public bool IsActive => false;

	public long StartTs => 0L;

	public long EnterStateEndTs => 0L;

	public long IdleStateEndTs => 0L;

	public long EndTs => 0L;

	public bool IsKnockedForward => false;

	public KnockdownModel(IPrimitiveData<long> endTs, IPrimitiveData<bool> isKnockedForward)
	{
	}

	public bool IsEnterState(long now)
	{
		return false;
	}

	public bool IsIdleState(long now)
	{
		return false;
	}

	public bool IsLeaveState(long now)
	{
		return false;
	}

	public void Start(long now, bool isKnockedForward)
	{
	}

	public void Stop()
	{
	}
}
