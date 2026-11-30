using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.PlotContainers
{
	[BinarySerializable]
	public class PlotContainerDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly long _003CBreachTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryCellsSizeDescription> _003CInventoryCellsSizeDescriptionFunc_003Ek__BackingField;

		public InventoryCellsSizeDescription InventoryCellsSizeDescription
		{
			get
			{
				return null;
			}
		}

		public long BreachTime
		{
			[CompilerGenerated]
			get
			{
				return _003CBreachTime_003Ek__BackingField;
			}
		}

		public Func<InventoryCellsSizeDescription> InventoryCellsSizeDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryCellsSizeDescriptionFunc_003Ek__BackingField;
			}
		}

		public PlotContainerDescription(string id, int index, Func<InventoryCellsSizeDescription> inventoryCellsSizeDescriptionFunc, long breachTime)
			: base(null, 0)
		{
		}
	}
}
