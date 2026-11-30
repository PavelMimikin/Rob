using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class CameraData : CompositeData
	{
		private readonly IPrimitiveData<int> _progress;

		private readonly IPrimitiveData<bool> _isBroken;

		private readonly IPrimitiveData<long> _alarmTs;

		public IPrimitiveData<int> Progress
		{
			get
			{
				return null;
			}
		}

		public IPrimitiveData<bool> IsBroken
		{
			get
			{
				return null;
			}
		}

		public IPrimitiveData<long> AlarmTs
		{
			get
			{
				return null;
			}
		}
	}
}
