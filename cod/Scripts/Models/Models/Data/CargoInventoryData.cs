using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.References.CargoInventory;

namespace Models.Data
{
	public class CargoInventoryData : ReferenceMapData<CargoInventorySlotDescription, CargoData>
	{
		[CompilerGenerated]
		private readonly CargoInventoryDescription _003CDescription_003Ek__BackingField;

		public CargoInventoryDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public CargoInventoryData(CargoInventoryDescription description)
			: base((IEnum<CargoInventorySlotDescription>)null, (Func<CargoInventorySlotDescription, CargoData>)null)
		{
		}
	}
}
