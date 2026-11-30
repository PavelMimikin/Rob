using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class CheatTeleportMessage : Message
	{
		private readonly IPrimitiveData<float> _x;

		private readonly IPrimitiveData<float> _y;

		private readonly IPrimitiveData<float> _z;

		private readonly IPrimitiveData<float> _lx;

		private readonly IPrimitiveData<float> _ly;

		private readonly IPrimitiveData<float> _lz;

		public override string Type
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

		public float Lx
		{
			get
			{
				return 0f;
			}
		}

		public float Ly
		{
			get
			{
				return 0f;
			}
		}

		public float Lz
		{
			get
			{
				return 0f;
			}
		}

		public CheatTeleportMessage(float x, float y, float z, float lx, float ly, float lz)
		{
		}

		public CheatTeleportMessage()
		{
		}
	}
}
