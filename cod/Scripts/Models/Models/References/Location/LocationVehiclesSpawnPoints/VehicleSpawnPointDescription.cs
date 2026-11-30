using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Location.LocationVehiclesSpawnPoints
{
	[BinarySerializable]
	public class VehicleSpawnPointDescription : MyEnumItem
	{
		public VehicleSpawnPointDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
