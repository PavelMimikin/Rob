using Models.Models.VehicleSuspensionSettingsOverride;
using Models.References.Vehicle;

namespace Models.Models.VehicleSuspensionSettings
{
	public class VehicleSuspensionSettingsModel
	{
		private readonly VehicleSuspensionDescription _suspensionDescription;

		private readonly VehicleSuspensionSettingsOverrideModel _overrideModel;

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

		public float SuspensionSpringLengthOnMaxCompression
		{
			get
			{
				return 0f;
			}
		}

		public float SuspensionSpringLengthOnMaxExtension
		{
			get
			{
				return 0f;
			}
		}

		public float MinDistanceAlongSuspensionSpringBetweenLinkAndGround
		{
			get
			{
				return 0f;
			}
		}

		public float MaxDistanceAlongSuspensionSpringBetweenLinkAndGround
		{
			get
			{
				return 0f;
			}
		}

		public VehicleSuspensionSettingsModel(VehicleSuspensionDescription suspensionDescription, VehicleSuspensionSettingsOverrideModel overrideModel)
		{
		}
	}
}
