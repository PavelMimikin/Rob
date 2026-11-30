using Models.Data.SettingsOverride.Cars;
using Models.References.Utils;

namespace Models.Models.CarTireFrictionSettingsOverride
{
	public class CarTireFrictionSettingsOverrideModel
	{
		private readonly CarTireFrictionSettingsOverrideData _data;

		private int _dataVersion;

		private Curve _fwLongFrictionCurve;

		private Curve _fwLatFrictionCurve;

		private Curve _bwLongFrictionCurve;

		private Curve _bwLatFrictionCurve;

		public bool OverrideEnabled
		{
			get
			{
				return false;
			}
		}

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

		public float FrictionForceApplyOffsetYAlongLinkDirection
		{
			get
			{
				return 0f;
			}
		}

		public CarTireFrictionSettingsOverrideModel(CarTireFrictionSettingsOverrideData data)
		{
		}

		public void SetOverrideData(byte[] fwLongFrictionCurve, byte[] fwLatFrictionCurve, float fwFrictionStiffness, float fwBlockFrictionStiffness, byte[] bwLongFrictionCurve, byte[] bwLatFrictionCurve, float bwFrictionStiffness, float bwBlockFrictionStiffness, float frictionForceApplyOffsetYAlongLinkDirection)
		{
		}

		private void AlignLocalVersionWithDataVersion()
		{
		}
	}
}
