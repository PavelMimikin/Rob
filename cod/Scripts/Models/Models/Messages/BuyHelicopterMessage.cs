using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Helicopter;

namespace Models.Messages
{
	public class BuyHelicopterMessage : Message
	{
		private readonly IPrimitiveData<HelicopterDescription> _helicopter;

		public HelicopterDescription Helicopter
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

		public BuyHelicopterMessage(HelicopterDescription helicopter)
		{
		}

		public BuyHelicopterMessage()
		{
		}
	}
}
