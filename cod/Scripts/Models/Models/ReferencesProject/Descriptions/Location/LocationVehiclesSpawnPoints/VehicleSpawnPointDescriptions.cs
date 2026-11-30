using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Location.LocationVehiclesSpawnPoints;

namespace Models.ReferencesProject.Descriptions.Location.LocationVehiclesSpawnPoints
{
	public static class VehicleSpawnPointDescriptions
	{
		private static readonly Enum<VehicleSpawnPointDescription> _enum;

		[CompilerGenerated]
		private static readonly VehicleSpawnPointDescription _003CParkingMeter1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly VehicleSpawnPointDescription _003CParkingMeter2_003Ek__BackingField;

		public static ReadOnlyEnum<VehicleSpawnPointDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static VehicleSpawnPointDescription ParkingMeter1
		{
			[CompilerGenerated]
			get
			{
				return _003CParkingMeter1_003Ek__BackingField;
			}
		}

		public static VehicleSpawnPointDescription ParkingMeter2
		{
			[CompilerGenerated]
			get
			{
				return _003CParkingMeter2_003Ek__BackingField;
			}
		}

		private static VehicleSpawnPointDescription New(string id)
		{
			return null;
		}
	}
}
