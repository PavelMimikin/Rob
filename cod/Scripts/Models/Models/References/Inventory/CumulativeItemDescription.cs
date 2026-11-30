using System;
using System.Runtime.CompilerServices;
using Models.References.RobberAuthority;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory
{
	[BinarySerializable]
	public class CumulativeItemDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<CumulativeItemTypeDescription> _003CTypeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxPointsAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CItemForConversionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<RobberAuthorityLevelDescription> _003CRequiredAuthorityLevelFunc_003Ek__BackingField;

		public Func<CumulativeItemTypeDescription> TypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTypeFunc_003Ek__BackingField;
			}
		}

		public CumulativeItemTypeDescription Type
		{
			get
			{
				return null;
			}
		}

		public int MaxPointsAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxPointsAmount_003Ek__BackingField;
			}
		}

		public Func<InventoryItemDescription> ItemForConversionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CItemForConversionFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription ItemForConversion
		{
			get
			{
				return null;
			}
		}

		public Func<RobberAuthorityLevelDescription> RequiredAuthorityLevelFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CRequiredAuthorityLevelFunc_003Ek__BackingField;
			}
		}

		public RobberAuthorityLevelDescription RequiredAuthorityLevel
		{
			get
			{
				return null;
			}
		}

		public CumulativeItemDescription(string id, int index, Func<CumulativeItemTypeDescription> typeFunc, int maxPointsAmount, Func<InventoryItemDescription> itemForConversionFunc, Func<RobberAuthorityLevelDescription> requiredAuthorityLevelFunc)
			: base(null, 0)
		{
		}
	}
}
