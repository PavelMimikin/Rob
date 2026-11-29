using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Models.RegionConnection;
using Models.References;

namespace Models.Models.UserRegion;

public class UserRegionModel
{
	private readonly IPrimitiveData<bool> _isJoining;

	private readonly IPrimitiveData<bool> _isLeaving;

	private readonly IPrimitiveData<bool> _isDataInRegion;

	private readonly IPrimitiveData<RegionClusterDescription> _region;

	private readonly IPrimitiveData<long> _leaveRegionCooldownTs;

	public RegionConnectionModel RegionConnectionModel { get; }

	public bool CanPerformInRegionActions => false;

	public bool CanPerformNotInRegionActions => false;

	public bool IsInProcess => false;

	public bool IsJoining => false;

	public bool IsLeaving => false;

	public RegionClusterDescription Region => null;

	private bool HasRegion => false;

	public bool IsInRegion => false;

	public bool IsDataInRegion => false;

	public long LeaveRegionCooldownTs
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public UserRegionModel(UserCommonPartData commonPart, UserClientPartData clientPart, IPrimitiveData<bool> isDataInRegion)
	{
	}

	public void StartJoin(RegionClusterDescription cluster)
	{
	}

	public void FinishJoin()
	{
	}

	public void StartLeave()
	{
	}

	public void SetDataReturned()
	{
	}

	public void StopLeave()
	{
	}

	public void FinishLeave()
	{
	}
}
