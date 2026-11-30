using System;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Car
{
	[BinarySerializable]
	public class CarRentConfig
	{
		[CompilerGenerated]
		private readonly Func<CarSlotDescription> _003CCarSlotForRentFunc_003Ek__BackingField;

		public Func<CarSlotDescription> CarSlotForRentFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCarSlotForRentFunc_003Ek__BackingField;
			}
		}

		public CarSlotDescription CarSlotForRent
		{
			get
			{
				return null;
			}
		}

		public CarRentConfig(Func<CarSlotDescription> carSlotForRentFunc)
		{
		}
	}
}
