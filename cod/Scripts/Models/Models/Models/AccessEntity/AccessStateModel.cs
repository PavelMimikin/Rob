using Framework.Replication.Data.Primitive;

namespace Models.Models.AccessEntity
{
	public class AccessStateModel
	{
		private readonly IPrimitiveData<long> _accessGrantEndTs;

		private readonly IPrimitiveData<bool> _isAccessGranted;

		public long AccessGrantedTs
		{
			get
			{
				return 0L;
			}
		}

		public bool IsIdle
		{
			get
			{
				return false;
			}
		}

		public bool IsGettingAccess
		{
			get
			{
				return false;
			}
		}

		public bool HasAccess
		{
			get
			{
				return false;
			}
		}

		public AccessStateModel(IPrimitiveData<long> accessGrantEndTs, IPrimitiveData<bool> isAccessGranted)
		{
		}

		public void StartAccessGetting(long endTs)
		{
		}

		public void SetAccessGranted()
		{
		}

		public void Reset()
		{
		}
	}
}
