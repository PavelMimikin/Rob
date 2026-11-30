using System;
using System.Runtime.CompilerServices;
using Models.Data;
using Models.References.Cargo;
using Models.References.CargoInventory;

namespace Models.Models.CargoInventorySlot
{
	public class CargoInventorySlotModel
	{
		private readonly CargoData _cargo;

		[CompilerGenerated]
		private readonly CargoInventorySlotDescription _003CDescription_003Ek__BackingField;

		public CargoInventorySlotDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		public CargoDescription Cargo
		{
			get
			{
				return null;
			}
		}

		public int CumulativePoints
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public CargoInventorySlotModel(CargoInventorySlotDescription description, CargoData cargo)
		{
		}

		public ValueTuple<CargoDescription, int> Get()
		{
			return default(ValueTuple<CargoDescription, int>);
		}

		public void Set(CargoDescription cargo, int cumulativePoints)
		{
		}

		public void Unset()
		{
		}
	}
}
