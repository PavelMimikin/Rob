using Framework.Replication.Data.Primitive;
using Models.References.Car;

namespace Models.Messages
{
	public class CheatSetCarSuspensionSettingsOverrideMessage : CheatSetVehicleSuspensionSettingsOverrideMessage
	{
		private readonly IPrimitiveData<CarDescription> _car;

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public CarDescription Car
		{
			get
			{
				return null;
			}
		}

		public CheatSetCarSuspensionSettingsOverrideMessage(CarDescription car, float suspensionRestLength, float suspensionUpperLimit, float suspensionLowerLimit, float suspensionSpringStiffnessPercent, float suspensionSpringDamperCompressionPercent, float suspensionSpringDamperReboundPercent, float wheelRadius)
			: base(0f, 0f, 0f, 0f, 0f, 0f, 0f)
		{
		}

		public CheatSetCarSuspensionSettingsOverrideMessage()
			: base(0f, 0f, 0f, 0f, 0f, 0f, 0f)
		{
		}

		private void AddProperties()
		{
		}
	}
}
