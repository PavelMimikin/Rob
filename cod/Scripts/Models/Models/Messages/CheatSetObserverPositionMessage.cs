using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class CheatSetObserverPositionMessage : Message
	{
		private readonly IPrimitiveData<float> _x;

		private readonly IPrimitiveData<float> _y;

		private readonly IPrimitiveData<float> _z;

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

		public CheatSetObserverPositionMessage(float x, float y, float z)
		{
		}

		public CheatSetObserverPositionMessage()
		{
		}
	}
}
