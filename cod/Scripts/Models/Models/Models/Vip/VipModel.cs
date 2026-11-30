using Framework.Replication.Data.Primitive;

namespace Models.Models.Vip
{
	public class VipModel
	{
		private readonly IPrimitiveData<long> _endTs;

		public long EndTs
		{
			get
			{
				return 0L;
			}
		}

		public VipModel(IPrimitiveData<long> endTs)
		{
		}

		public bool IsActive(long now)
		{
			return false;
		}

		public void Activate(long endTs)
		{
		}

		public void Deactivate()
		{
		}
	}
}
