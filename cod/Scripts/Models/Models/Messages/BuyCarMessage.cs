using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Car;

namespace Models.Messages
{
	public class BuyCarMessage : Message
	{
		private readonly IPrimitiveData<CarDescription> _car;

		public CarDescription Car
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

		public BuyCarMessage(CarDescription car)
		{
		}

		public BuyCarMessage()
		{
		}
	}
}
