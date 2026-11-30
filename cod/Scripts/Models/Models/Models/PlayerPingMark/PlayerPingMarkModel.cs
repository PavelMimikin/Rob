using Framework.Replication.Data.Primitive;
using Models.References;

namespace Models.Models.PlayerPingMark
{
	public class PlayerPingMarkModel
	{
		private readonly IPrimitiveData<float> _x;

		private readonly IPrimitiveData<float> _y;

		private readonly IPrimitiveData<float> _z;

		private readonly IPrimitiveData<long> _ts;

		private readonly IPrimitiveData<PingMarkTypeDescription> _type;

		public float X
		{
			get
			{
				return 0f;
			}
		}

		public float Y
		{
			get
			{
				return 0f;
			}
		}

		public float Z
		{
			get
			{
				return 0f;
			}
		}

		public long Ts
		{
			get
			{
				return 0L;
			}
		}

		public PingMarkTypeDescription Type
		{
			get
			{
				return null;
			}
		}

		public PlayerPingMarkModel(IPrimitiveData<PingMarkTypeDescription> type, IPrimitiveData<float> x, IPrimitiveData<float> y, IPrimitiveData<float> z, IPrimitiveData<long> ts)
		{
		}

		public void Set(PingMarkTypeDescription type, long ts, float x, float y, float z)
		{
		}
	}
}
