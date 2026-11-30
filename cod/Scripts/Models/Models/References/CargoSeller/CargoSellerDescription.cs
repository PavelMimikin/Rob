using System;
using System.Runtime.CompilerServices;
using Models.References.Cargo;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoSeller
{
	[BinarySerializable]
	public class CargoSellerDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<CargoDescription> _003CCargoDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CPrice_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsSelfSettlementLocked_003Ek__BackingField;

		public Func<CargoDescription> CargoDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoDescriptionFunc_003Ek__BackingField;
			}
		}

		public CargoDescription CargoDescription
		{
			get
			{
				return null;
			}
		}

		public int Price
		{
			[CompilerGenerated]
			get
			{
				return _003CPrice_003Ek__BackingField;
			}
		}

		public bool IsSelfSettlementLocked
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSelfSettlementLocked_003Ek__BackingField;
			}
		}

		public CargoSellerDescription(string id, int index, Func<CargoDescription> cargoDescriptionFunc, int price, bool isSelfSettlementLocked)
			: base(null, 0)
		{
		}
	}
}
