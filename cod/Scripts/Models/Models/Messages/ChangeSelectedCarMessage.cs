using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Car;

namespace Models.Messages
{
	public class ChangeSelectedCarMessage : Message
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

		public ChangeSelectedCarMessage(CarDescription description)
		{
		}

		public ChangeSelectedCarMessage()
		{
		}
	}
}
