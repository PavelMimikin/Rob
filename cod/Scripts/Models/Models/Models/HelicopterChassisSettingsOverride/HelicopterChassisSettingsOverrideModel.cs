using Models.Data.SettingsOverride.Helicopters;

namespace Models.Models.HelicopterChassisSettingsOverride
{
	public class HelicopterChassisSettingsOverrideModel
	{
		private readonly HelicopterChassisSettingsOverrideData _data;

		public bool OverrideEnabled
		{
			get
			{
				return false;
			}
		}

		public float FrictionAcceleration
		{
			get
			{
				return 0f;
			}
		}

		public HelicopterChassisSettingsOverrideModel(HelicopterChassisSettingsOverrideData data)
		{
		}

		public void SetOverrideData(float frictionAcceleration)
		{
		}
	}
}
