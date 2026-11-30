using Models.Data.SettingsOverride.Cars;

namespace Models.Models.CarBurnoutSettingsOverride
{
	public class CarBurnoutSettingsOverrideModel
	{
		private readonly CarBurnoutSettingsOverrideData _data;

		public bool OverrideEnabled
		{
			get
			{
				return false;
			}
		}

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

		public CarBurnoutSettingsOverrideModel(CarBurnoutSettingsOverrideData data)
		{
		}

		public void SetOverrideData(float burnoutStartMaxLinearVelocity, float burnoutStartMaxAngularVelocity, float burnoutMaxLinearVelocity, float burnoutMaxAngularVelocity, float torqueAcceleration, float rotationAxisPairFrictionStiffness, float outerFrictionStiffness)
		{
		}
	}
}
