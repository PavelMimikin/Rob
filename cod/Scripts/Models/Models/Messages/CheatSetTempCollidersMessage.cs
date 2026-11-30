using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class CheatSetTempCollidersMessage : Message
	{
		private readonly IPrimitiveData<byte[]> _data;

		public byte[] Data
		{
			get
			{
				return null;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public CheatSetTempCollidersMessage(byte[] data)
		{
		}

		public CheatSetTempCollidersMessage()
		{
		}
	}
}
