using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.Data.Car;
using Models.References.Car;

namespace Models.Data.Settlement.Vehicle
{
	public class DatabaseCarSlotData : DatabaseVehicleSlotData<CarDescription>
	{
		[CompilerGenerated]
		private readonly CarUpgradesSlotsData _003CUpgradesSlots_003Ek__BackingField;

		public CarUpgradesSlotsData UpgradesSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CUpgradesSlots_003Ek__BackingField;
			}
		}

		public DatabaseCarSlotData()
			: base((ReadOnlyEnum<CarDescription>)null)
		{
		}
	}
}
