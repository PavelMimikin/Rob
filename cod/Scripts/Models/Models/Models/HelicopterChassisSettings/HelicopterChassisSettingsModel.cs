using Models.Models.HelicopterChassisSettingsOverride;
using Models.References.Helicopter;

namespace Models.Models.HelicopterChassisSettings
{
	public class HelicopterChassisSettingsModel
	{
		private readonly HelicopterChassisDescription _description;

		private readonly HelicopterChassisSettingsOverrideModel _overrideModel;

		public float FrictionAcceleration
		{
			get
			{
				return 0f;
			}
		}

		public HelicopterChassisSettingsModel(HelicopterChassisDescription description, HelicopterChassisSettingsOverrideModel overrideModel)
		{
		}
	}
}
