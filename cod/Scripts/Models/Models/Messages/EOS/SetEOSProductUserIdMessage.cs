using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.EOS
{
	public class SetEOSProductUserIdMessage : Message
	{
		private readonly IPrimitiveData<string> _productUserId;

		private readonly IPrimitiveData<string> _jwt;

		public string ProductUserId
		{
			get
			{
				return null;
			}
		}

		public string JWT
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

		public SetEOSProductUserIdMessage(string productUserId, string jwt)
		{
		}

		public SetEOSProductUserIdMessage()
		{
		}
	}
}
