using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Helicopter;

namespace Models.Messages;

public class CheatSetHelicopterChassisSettingsOverrideMessage : Message
{
	private readonly IPrimitiveData<HelicopterDescription> _helicopter;

	private readonly IPrimitiveData<float> _frictionAcceleration;

	public override string Type => null;

	public HelicopterDescription Helicopter => null;

	public float FrictionAcceleration => 0f;

	public CheatSetHelicopterChassisSettingsOverrideMessage(HelicopterDescription helicopter, float frictionAcceleration)
	{
	}

	public CheatSetHelicopterChassisSettingsOverrideMessage()
	{
	}
}
