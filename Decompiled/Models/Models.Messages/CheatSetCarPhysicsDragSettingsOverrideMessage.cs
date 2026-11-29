using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Car;

namespace Models.Messages;

public class CheatSetCarPhysicsDragSettingsOverrideMessage : Message
{
	private readonly IPrimitiveData<CarDescription> _car;

	private readonly IPrimitiveData<float> _notFullGroundedAngularDrag;

	private readonly IPrimitiveData<float> _fullGroundedAngularDragZ;

	public override string Type => null;

	public CarDescription Car => null;

	public float NotFullGroundedAngularDrag => 0f;

	public float FullGroundedAngularDragZ => 0f;

	public CheatSetCarPhysicsDragSettingsOverrideMessage(CarDescription car, float notFullGroundedAngularDrag, float fullGroundedAngularDragZ)
	{
	}

	public CheatSetCarPhysicsDragSettingsOverrideMessage()
	{
	}
}
