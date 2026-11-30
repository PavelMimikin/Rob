using System;
using System.Runtime.CompilerServices;
using Models.References.Cargo;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory
{
	[BinarySerializable]
	public class CumulativeCargoDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CMaxPointsAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoDescription> _003CCargoForConversionFunc_003Ek__BackingField;

		public int MaxPointsAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxPointsAmount_003Ek__BackingField;
			}
		}

		public Func<CargoDescription> CargoForConversionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoForConversionFunc_003Ek__BackingField;
			}
		}

		public CargoDescription CargoForConversion
		{
			get
			{
				return null;
			}
		}

		public CumulativeCargoDescription(string id, int index, int maxPointsAmount, Func<CargoDescription> cargoForConversionFunc)
			: base(null, 0)
		{
		}
	}
}
