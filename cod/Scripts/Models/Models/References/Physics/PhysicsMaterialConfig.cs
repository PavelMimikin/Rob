using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Physics
{
	[BinarySerializable]
	public class PhysicsMaterialConfig
	{
		[CompilerGenerated]
		private readonly float _003CPlayerRestitution_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CPlayerFriction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CVehicleRestitution_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CVehicleFriction_003Ek__BackingField;

		public float PlayerRestitution
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerRestitution_003Ek__BackingField;
			}
		}

		public float PlayerFriction
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerFriction_003Ek__BackingField;
			}
		}

		public float VehicleRestitution
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleRestitution_003Ek__BackingField;
			}
		}

		public float VehicleFriction
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleFriction_003Ek__BackingField;
			}
		}

		public PhysicsMaterialConfig(float playerRestitution, float playerFriction, float vehicleRestitution, float vehicleFriction)
		{
		}
	}
}
