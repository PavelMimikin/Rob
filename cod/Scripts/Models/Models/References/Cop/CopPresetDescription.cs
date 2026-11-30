using System;
using System.Runtime.CompilerServices;
using Models.References.Car;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Cop
{
	[BinarySerializable]
	public class CopPresetDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<PoliceBadgeDescription> _003CPriceBadgeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CPriceAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CopCustomizeDescription> _003CCustomizeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CopEquipDescription _003CEquip_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CarDescription> _003CCarFunc_003Ek__BackingField;

		public Func<PoliceBadgeDescription> PriceBadgeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CPriceBadgeFunc_003Ek__BackingField;
			}
		}

		public PoliceBadgeDescription PriceBadge
		{
			get
			{
				return null;
			}
		}

		public int PriceAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CPriceAmount_003Ek__BackingField;
			}
		}

		public Func<CopCustomizeDescription> CustomizeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCustomizeFunc_003Ek__BackingField;
			}
		}

		public CopCustomizeDescription Customize
		{
			get
			{
				return null;
			}
		}

		public CopEquipDescription Equip
		{
			[CompilerGenerated]
			get
			{
				return _003CEquip_003Ek__BackingField;
			}
		}

		public Func<CarDescription> CarFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCarFunc_003Ek__BackingField;
			}
		}

		public CarDescription Car
		{
			get
			{
				return null;
			}
		}

		public bool HasPrice
		{
			get
			{
				return false;
			}
		}

		public CopPresetDescription(string id, int index, Func<PoliceBadgeDescription> priceBadgeFunc, int priceAmount, Func<CopCustomizeDescription> customizeFunc, CopEquipDescription equip, Func<CarDescription> carFunc)
			: base(null, 0)
		{
		}
	}
}
