using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.EOS
{
	public class AntiCheatClientToServerMessage : Message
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

		public AntiCheatClientToServerMessage(byte[] data)
		{
		}

		public AntiCheatClientToServerMessage()
		{
		}
	}
}
