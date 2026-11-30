using Framework.Replication.Data.Primitive;
using Models.References.Helicopter;

namespace Models.Messages
{
	public class CheatSetHelicopterSuspensionSettingsOverrideMessage : CheatSetVehicleSuspensionSettingsOverrideMessage
	{
		private readonly IPrimitiveData<HelicopterDescription> _helicopter;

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

		public CheatSetHelicopterSuspensionSettingsOverrideMessage(HelicopterDescription helicopter, float suspensionRestLength, float suspensionUpperLimit, float suspensionLowerLimit, float suspensionSpringStiffnessPercent, float suspensionSpringDamperCompressionPercent, float suspensionSpringDamperReboundPercent, float wheelRadius)
			: base(0f, 0f, 0f, 0f, 0f, 0f, 0f)
		{
		}

		public CheatSetHelicopterSuspensionSettingsOverrideMessage()
			: base(0f, 0f, 0f, 0f, 0f, 0f, 0f)
		{
		}

		private void AddProperties()
		{
		}
	}
}
