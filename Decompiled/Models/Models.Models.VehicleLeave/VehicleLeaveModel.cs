using Framework.Replication.Data.Primitive;

namespace Models.Models.VehicleLeave;

public class VehicleLeaveModel
{
	private readonly IPrimitiveData<long> _endTs;

	public bool IsActive => false;

	public long EndTs => 0L;

	public VehicleLeaveModel(IPrimitiveData<long> endTs)
	{
	}

	public void Start(long now)
	{
	}

	public void Stop()
	{
	}
}
