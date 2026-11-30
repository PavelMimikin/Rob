using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class CheatTeleportSpawnedCarMessage : Message
	{
		private readonly IPrimitiveData<float> _x;

		private readonly IPrimitiveData<float> _y;

		private readonly IPrimitiveData<float> _z;

		private readonly IPrimitiveData<float> _ox;

		private readonly IPrimitiveData<float> _oy;

		private readonly IPrimitiveData<float> _oz;

		private readonly IPrimitiveData<float> _ow;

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

		public float Ox
		{
			get
			{
				return 0f;
			}
		}

		public float Oy
		{
			get
			{
				return 0f;
			}
		}

		public float Oz
		{
			get
			{
				return 0f;
			}
		}

		public float Ow
		{
			get
			{
				return 0f;
			}
		}

		public CheatTeleportSpawnedCarMessage(float x, float y, float z, float ox, float oy, float oz, float ow)
		{
		}

		public CheatTeleportSpawnedCarMessage()
		{
		}
	}
}
