using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Car;

namespace Models.Messages;

public class ChangeSelectedCarMessage : Message
{
	private readonly IPrimitiveData<CarDescription> _car;

	public CarDescription Car => null;

	public override string Type => null;

	public ChangeSelectedCarMessage(CarDescription description)
	{
	}

	public ChangeSelectedCarMessage()
	{
	}
}
