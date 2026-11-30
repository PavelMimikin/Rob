using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References;

namespace Models.Messages
{
	public class PingMarkMessage : Message
	{
		private readonly IPrimitiveData<PingMarkTypeDescription> _type;

		private readonly IPrimitiveData<float> _x;

		private readonly IPrimitiveData<float> _y;

		private readonly IPrimitiveData<float> _z;

		public PingMarkTypeDescription MarkType
		{
			get
			{
				return null;
			}
		}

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

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public PingMarkMessage(PingMarkTypeDescription type, float x, float y, float z)
		{
		}

		public PingMarkMessage()
		{
		}
	}
}
