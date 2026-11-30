using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Data.Car;
using Models.Data.Settlement.Vehicle;
using Models.References.Car;

namespace Models.Data
{
	public class PlotCarData : PlotVehicleData<CarDescription>
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsHoodOpened_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarUpgradesSlotsData _003CUpgradesSlots_003Ek__BackingField;

		public IPrimitiveData<bool> IsHoodOpened
		{
			[CompilerGenerated]
			get
			{
				return _003CIsHoodOpened_003Ek__BackingField;
			}
		}

		public CarUpgradesSlotsData UpgradesSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CUpgradesSlots_003Ek__BackingField;
			}
		}

		public PlotCarData(DatabaseCarSlotData data)
			: base((DatabaseVehicleSlotData<CarDescription>)null)
		{
		}
	}
}
