using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Helicopter;

namespace Models.Messages;

public class CheatSetHelicopterEngineSettingsOverrideMessage : Message
{
	private readonly IPrimitiveData<HelicopterDescription> _helicopter;

	private readonly IPrimitiveData<long> _startDuration;

	private readonly IPrimitiveData<long> _stopDuration;

	private readonly IPrimitiveData<float> _minNormalizedSpeedForHandling;

	public override string Type => null;

	public HelicopterDescription Helicopter => null;

	public long StartDuration => 0L;

	public long StopDuration => 0L;

	public float MinNormalizedSpeedForHandling => 0f;

	public CheatSetHelicopterEngineSettingsOverrideMessage(HelicopterDescription helicopter, long startDuration, long stopDuration, float minNormalizedSpeedForHandling)
	{
	}

	public CheatSetHelicopterEngineSettingsOverrideMessage()
	{
	}
}
