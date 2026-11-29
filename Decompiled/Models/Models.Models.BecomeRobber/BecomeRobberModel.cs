using Framework.Replication.Data.Primitive;
using Models.References;

namespace Models.Models.BecomeRobber;

public class BecomeRobberModel
{
	private readonly IPrimitiveData<long> _ts;

	private readonly IPrimitiveData<MutuallyExclusiveProcessesDescription> _mutuallyExclusiveProcess;

	private readonly MutuallyExclusiveProcessesDescription _process;

	public bool IsActive => false;

	public long EndTs => 0L;

	public BecomeRobberModel(IPrimitiveData<long> ts, IPrimitiveData<MutuallyExclusiveProcessesDescription> mutuallyExclusiveProcess)
	{
	}

	public void Start(long now)
	{
	}

	public void Stop()
	{
	}
}
