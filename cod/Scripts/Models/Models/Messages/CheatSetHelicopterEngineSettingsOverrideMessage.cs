using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Helicopter;

namespace Models.Messages
{
	public class CheatSetHelicopterEngineSettingsOverrideMessage : Message
	{
		private readonly IPrimitiveData<HelicopterDescription> _helicopter;

		private readonly IPrimitiveData<long> _startDuration;

		private readonly IPrimitiveData<long> _stopDuration;

		private readonly IPrimitiveData<float> _minNormalizedSpeedForHandling;

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public HelicopterDescription Helicopter
		{
			get
			{
				return null;
			}
		}

		public long StartDuration
		{
			get
			{
				return 0L;
			}
		}

		public long StopDuration
		{
			get
			{
				return 0L;
			}
		}

		public float MinNormalizedSpeedForHandling
		{
			get
			{
				return 0f;
			}
		}

		public CheatSetHelicopterEngineSettingsOverrideMessage(HelicopterDescription helicopter, long startDuration, long stopDuration, float minNormalizedSpeedForHandling)
		{
		}

		public CheatSetHelicopterEngineSettingsOverrideMessage()
		{
		}
	}
}
