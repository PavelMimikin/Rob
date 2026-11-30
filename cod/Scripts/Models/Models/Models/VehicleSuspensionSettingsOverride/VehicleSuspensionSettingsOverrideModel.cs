using Models.Data.SettingsOverride.Vehicles;

namespace Models.Models.VehicleSuspensionSettingsOverride
{
	public class VehicleSuspensionSettingsOverrideModel
	{
		private readonly VehicleSuspensionSettingsOverrideData _data;

		public bool OverrideEnabled
		{
			get
			{
				return false;
			}
		}

		public float SuspensionRestLength
		{
			get
			{
				return 0f;
			}
		}

		public float SuspensionUpperLimit
		{
			get
			{
				return 0f;
			}
		}

		public float SuspensionLowerLimit
		{
			get
			{
				return 0f;
			}
		}

		public float SuspensionSpringStiffnessPercent
		{
			get
			{
				return 0f;
			}
		}

		public float SuspensionSpringDamperCompressionPercent
		{
			get
			{
				return 0f;
			}
		}

		public float SuspensionSpringDamperReboundPercent
		{
			get
			{
				return 0f;
			}
		}

		public float WheelRadius
		{
			get
			{
				return 0f;
			}
		}

		public VehicleSuspensionSettingsOverrideModel(VehicleSuspensionSettingsOverrideData data)
		{
		}

		public void SetOverrideData(float suspensionRestLength, float suspensionUpperLimit, float suspensionLowerLimit, float suspensionSpringStiffnessPercent, float suspensionSpringDamperCompressionPercent, float suspensionSpringDamperReboundPercent, float wheelRadius)
		{
		}
	}
}
