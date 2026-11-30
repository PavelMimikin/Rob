using Models.Models.CarSteeringSettingsOverride;
using Models.References.Car;
using Models.References.Utils;

namespace Models.Models.CarSteeringSettings
{
	public class CarSteeringSettingsModel
	{
		private readonly CarSteeringDescription _steeringDescription;

		private readonly CarSteeringSettingsOverrideModel _overrideModel;

		public Curve MaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve
		{
			get
			{
				return null;
			}
		}

		public float MaxSteeringAngle
		{
			get
			{
				return 0f;
			}
		}

		public Curve SteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve
		{
			get
			{
				return null;
			}
		}

		public float SteeringAngleChangeSpeed
		{
			get
			{
				return 0f;
			}
		}

		public CarSteeringSettingsModel(CarSteeringDescription steeringDescription, CarSteeringSettingsOverrideModel overrideModel)
		{
		}
	}
}
