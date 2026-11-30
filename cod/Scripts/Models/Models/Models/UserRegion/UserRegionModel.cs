using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Models.RegionConnection;
using Models.References;

namespace Models.Models.UserRegion
{
	public class UserRegionModel
	{
		private readonly IPrimitiveData<bool> _isJoining;

		private readonly IPrimitiveData<bool> _isLeaving;

		private readonly IPrimitiveData<bool> _isDataInRegion;

		private readonly IPrimitiveData<RegionClusterDescription> _region;

		private readonly IPrimitiveData<long> _leaveRegionCooldownTs;

		[CompilerGenerated]
		private readonly RegionConnectionModel _003CRegionConnectionModel_003Ek__BackingField;

		public RegionConnectionModel RegionConnectionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRegionConnectionModel_003Ek__BackingField;
			}
		}

		public bool CanPerformInRegionActions
		{
			get
			{
				return false;
			}
		}

		public bool CanPerformNotInRegionActions
		{
			get
			{
				return false;
			}
		}

		public bool IsInProcess
		{
			get
			{
				return false;
			}
		}

		public bool IsJoining
		{
			get
			{
				return false;
			}
		}

		public bool IsLeaving
		{
			get
			{
				return false;
			}
		}

		public RegionClusterDescription Region
		{
			get
			{
				return null;
			}
		}

		private bool HasRegion
		{
			get
			{
				return false;
			}
		}

		public bool IsInRegion
		{
			get
			{
				return false;
			}
		}

		public bool IsDataInRegion
		{
			get
			{
				return false;
			}
		}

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
}
