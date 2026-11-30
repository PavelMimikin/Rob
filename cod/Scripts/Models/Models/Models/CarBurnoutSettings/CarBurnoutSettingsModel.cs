using Models.Models.CarBurnoutSettingsOverride;
using Models.References.Car;

namespace Models.Models.CarBurnoutSettings
{
	public class CarBurnoutSettingsModel
	{
		private readonly CarBurnoutDescription _burnoutDescription;

		private readonly CarBurnoutSettingsOverrideModel _overrideModel;

		public float BurnoutStartMaxLinearVelocity
		{
			get
			{
				return 0f;
			}
		}

		public float BurnoutStartMaxAngularVelocity
		{
			get
			{
				return 0f;
			}
		}

		public float BurnoutMaxLinearVelocity
		{
			get
			{
				return 0f;
			}
		}

		public float BurnoutMaxAngularVelocity
		{
			get
			{
				return 0f;
			}
		}

		public float BurnoutStartMaxLinearVelocitySqr
		{
			get
			{
				return 0f;
			}
		}

		public float BurnoutStartMaxAngularVelocitySqr
		{
			get
			{
				return 0f;
			}
		}

		public float BurnoutMaxLinearVelocitySqr
		{
			get
			{
				return 0f;
			}
		}

		public float BurnoutMaxAngularVelocitySqr
		{
			get
			{
				return 0f;
			}
		}

		public float TorqueAcceleration
		{
			get
			{
				return 0f;
			}
		}

		public float RotationAxisPairFrictionStiffness
		{
			get
			{
				return 0f;
			}
		}

		public float OuterFrictionStiffness
		{
			get
			{
				return 0f;
			}
		}

		public CarBurnoutSettingsModel(CarBurnoutDescription burnoutDescription, CarBurnoutSettingsOverrideModel overrideModel)
		{
		}
	}
}
