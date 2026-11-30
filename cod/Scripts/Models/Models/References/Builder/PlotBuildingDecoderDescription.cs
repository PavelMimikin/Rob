using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Builder
{
	[BinarySerializable]
	public class PlotBuildingDecoderDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly long _003CCastDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CDefensePoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CItemFunc_003Ek__BackingField;

		public long CastDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CCastDuration_003Ek__BackingField;
			}
		}

		public int DefensePoints
		{
			[CompilerGenerated]
			get
			{
				return _003CDefensePoints_003Ek__BackingField;
			}
		}

		public Func<InventoryItemDescription> ItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CItemFunc_003Ek__BackingField;
			}
		}

		public PlotBuildingDecoderDescription(string id, int index, int defensePoints, long castDuration, Func<InventoryItemDescription> itemFunc)
			: base(null, 0)
		{
		}

		public InventoryItemDescription GetItem()
		{
			return null;
		}
	}
}
