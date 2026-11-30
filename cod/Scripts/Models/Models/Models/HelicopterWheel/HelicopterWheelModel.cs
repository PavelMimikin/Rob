using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Data.Helicopter;
using Models.Models.TickDataModels.Helicopter.Wheel;
using Models.Models.VehicleSuspensionSettings;
using Models.Models.VehicleWheelSpring;
using Models.References.Vehicle;

namespace Models.Models.HelicopterWheel
{
	public class HelicopterWheelModel
	{
		private readonly VehicleWheelDescription _description;

		[CompilerGenerated]
		private readonly VehicleWheelSpringModel _003CSpringLength_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HelicopterWheelTickDataModel _003CTickData_003Ek__BackingField;

		public bool IsForward
		{
			get
			{
				return false;
			}
		}

		public bool IsLeft
		{
			get
			{
				return false;
			}
		}

		public Vector3 LinkLocalOffsetFromCenterOfMass
		{
			get
			{
				return default(Vector3);
			}
		}

		public VehicleWheelSpringModel SpringLength
		{
			[CompilerGenerated]
			get
			{
				return _003CSpringLength_003Ek__BackingField;
			}
		}

		public HelicopterWheelTickDataModel TickData
		{
			[CompilerGenerated]
			get
			{
				return _003CTickData_003Ek__BackingField;
			}
		}

		public HelicopterWheelModel(HelicopterWheelData data, VehicleWheelDescription description, VehicleSuspensionSettingsModel settings)
		{
		}
	}
}
