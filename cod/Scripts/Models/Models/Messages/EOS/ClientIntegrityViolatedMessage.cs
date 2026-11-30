using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.EOS
{
	public class ClientIntegrityViolatedMessage : Message
	{
		private readonly IPrimitiveData<int> _violationType;

		public int ViolationType
		{
			get
			{
				return 0;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public ClientIntegrityViolatedMessage(int violationType)
		{
		}

		public ClientIntegrityViolatedMessage()
		{
		}
	}
}
