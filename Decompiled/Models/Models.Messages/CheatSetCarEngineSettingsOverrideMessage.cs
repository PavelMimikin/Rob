using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Car;

namespace Models.Messages;

public class CheatSetCarEngineSettingsOverrideMessage : Message
{
	private readonly IPrimitiveData<CarDescription> _car;

	private readonly IPrimitiveData<long> _startDuration;

	private readonly IPrimitiveData<long> _stopDuration;

	private readonly IPrimitiveData<float> _minNormalizedSpeedForHandling;

	public override string Type => null;

	public CarDescription Car => null;

	public long StartDuration => 0L;

	public long StopDuration => 0L;

	public float MinNormalizedSpeedForHandling => 0f;

	public CheatSetCarEngineSettingsOverrideMessage(CarDescription car, long startDuration, long stopDuration, float minNormalizedSpeedForHandling)
	{
	}

	public CheatSetCarEngineSettingsOverrideMessage()
	{
	}
}
