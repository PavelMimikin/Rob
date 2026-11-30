using Framework.Replication.Data.Primitive;

namespace Models.Models.QuickSlotSelectProgress
{
	public class QuickSlotSelectProgressModel
	{
		private readonly IPrimitiveData<long> _ts;

		public long EndTs
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public bool IsInProcess
		{
			get
			{
				return false;
			}
		}

		public QuickSlotSelectProgressModel(IPrimitiveData<long> ts)
		{
		}
	}
}
