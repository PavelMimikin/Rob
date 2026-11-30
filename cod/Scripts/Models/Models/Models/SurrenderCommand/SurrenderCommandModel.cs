using Framework.Replication.Data.Primitive;

namespace Models.Models.SurrenderCommand
{
	public class SurrenderCommandModel
	{
		private readonly IPrimitiveData<long> _ts;

		public long Ts
		{
			get
			{
				return 0L;
			}
		}

		public SurrenderCommandModel(IPrimitiveData<long> ts)
		{
		}

		public void Set(long now)
		{
		}

		public bool IsCooldownActive(long now)
		{
			return false;
		}

		public bool IsScreamActive(long now)
		{
			return false;
		}
	}
}
