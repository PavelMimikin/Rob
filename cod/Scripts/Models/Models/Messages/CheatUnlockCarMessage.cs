using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Car;

namespace Models.Messages
{
	public class CheatUnlockCarMessage : Message
	{
		private readonly IPrimitiveData<CarDescription> _description;

		public CarDescription Description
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

		public CheatUnlockCarMessage(CarDescription description)
		{
		}

		public CheatUnlockCarMessage()
		{
		}
	}
}
