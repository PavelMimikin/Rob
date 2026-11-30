using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Location.LocationVehiclesSpawnPoints
{
	[BinarySerializable]
	public class VehicleSpawnConfig
	{
		[CompilerGenerated]
		private readonly long _003CSpawnDelay_003Ek__BackingField;

		public long SpawnDelay
		{
			[CompilerGenerated]
			get
			{
				return _003CSpawnDelay_003Ek__BackingField;
			}
		}

		public VehicleSpawnConfig(long spawnDelay)
		{
		}
	}
}
