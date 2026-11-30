using Framework.Replication.Data.Primitive;

namespace Models.Models.Hits
{
	public class HitsModel
	{
		private readonly IPrimitiveData<long> _mask;

		private readonly IPrimitiveData<long> _ts;

		private long _tempMask;

		public long Ts
		{
			get
			{
				return 0L;
			}
		}

		public long Mask
		{
			get
			{
				return 0L;
			}
		}

		public HitsModel(IPrimitiveData<long> mask, IPrimitiveData<long> ts)
		{
		}

		public void SetHit(float x, float z, long ts)
		{
		}

		public void ApplyData()
		{
		}
	}
}
