using Models.Models.CarTireFrictionSettingsOverride;
using Models.References.Car;
using Models.References.Utils;

namespace Models.Models.CarTireFrictionSettings
{
	public class CarTireFrictionSettingsModel
	{
		private readonly CarTireFrictionDescription _tireFrictionDescription;

		private readonly CarTireFrictionSettingsOverrideModel _overrideModel;

		public Curve FWLongFrictionCurve
		{
			get
			{
				return null;
			}
		}

		public Curve FWLatFrictionCurve
		{
			get
			{
				return null;
			}
		}

		public float FWFrictionStiffness
		{
			get
			{
				return 0f;
			}
		}

		public float FWBlockFrictionStiffness
		{
			get
			{
				return 0f;
			}
		}

		public Curve BWLongFrictionCurve
		{
			get
			{
				return null;
			}
		}

		public Curve BWLatFrictionCurve
		{
			get
			{
				return null;
			}
		}

		public float BWFrictionStiffness
		{
			get
			{
				return 0f;
			}
		}

		public float BWBlockFrictionStiffness
		{
			get
			{
				return 0f;
			}
		}

		public float MaxSlipRatio
		{
			get
			{
				return 0f;
			}
		}

		public float SlipRatioSlippingThreshold
		{
			get
			{
				return 0f;
			}
		}

		public float FrictionForceApplyOffsetYAlongLinkDirection
		{
			get
			{
				return 0f;
			}
		}

		public CarTireFrictionSettingsModel(CarTireFrictionDescription tireFrictionDescription, CarTireFrictionSettingsOverrideModel overrideModel)
		{
		}
	}
}
