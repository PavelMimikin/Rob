using Framework.Replication.Data.Primitive;
using Models.References.Ban;

namespace Models.Models.Ban
{
	public class BanModel
	{
		private readonly IPrimitiveData<long> _endTs;

		private readonly IPrimitiveData<BanReasonDescription> _reason;

		public long EndTs
		{
			get
			{
				return 0L;
			}
		}

		public BanReasonDescription Reason
		{
			get
			{
				return null;
			}
		}

		public BanModel(IPrimitiveData<long> endTs, IPrimitiveData<BanReasonDescription> reason)
		{
		}

		public bool IsBanned(long now)
		{
			return false;
		}

		public void Ban(long endTs, BanReasonDescription reason)
		{
		}

		public void Unban()
		{
		}

		private void Set(long endTs, BanReasonDescription reason)
		{
		}
	}
}
