using Framework.Replication.Enum;
using Models.References.Helicopter;

namespace Models.Data.Settlement.Vehicle
{
	public class DatabaseHelicopterSlotData : DatabaseVehicleSlotData<HelicopterDescription>
	{
		public DatabaseHelicopterSlotData()
			: base((ReadOnlyEnum<HelicopterDescription>)null)
		{
		}
	}
}
