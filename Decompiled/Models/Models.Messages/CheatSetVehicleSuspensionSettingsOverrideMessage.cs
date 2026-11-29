using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public abstract class CheatSetVehicleSuspensionSettingsOverrideMessage : Message
{
	private readonly IPrimitiveData<float> _suspensionRestLength;

	private readonly IPrimitiveData<float> _suspensionUpperLimit;

	private readonly IPrimitiveData<float> _suspensionLowerLimit;

	private readonly IPrimitiveData<float> _suspensionSpringStiffnessPercent;

	private readonly IPrimitiveData<float> _suspensionSpringDamperCompressionPercent;

	private readonly IPrimitiveData<float> _suspensionSpringDamperReboundPercent;

	private readonly IPrimitiveData<float> _wheelRadius;

	public float SuspensionRestLength => 0f;

	public float SuspensionUpperLimit => 0f;

	public float SuspensionLowerLimit => 0f;

	public float SuspensionSpringStiffnessPercent => 0f;

	public float SuspensionSpringDamperCompressionPercent => 0f;

	public float SuspensionSpringDamperReboundPercent => 0f;

	public float WheelRadius => 0f;

	protected CheatSetVehicleSuspensionSettingsOverrideMessage(float suspensionRestLength, float suspensionUpperLimit, float suspensionLowerLimit, float suspensionSpringStiffnessPercent, float suspensionSpringDamperCompressionPercent, float suspensionSpringDamperReboundPercent, float wheelRadius)
	{
	}

	protected CheatSetVehicleSuspensionSettingsOverrideMessage()
	{
	}
}
