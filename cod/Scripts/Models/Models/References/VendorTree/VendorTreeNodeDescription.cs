using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.VendorTree
{
	[BinarySerializable]
	public class VendorTreeNodeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CItemFunc_003Ek__BackingField;

		public Func<InventoryItemDescription> ItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CItemFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription Item
		{
			get
			{
				return null;
			}
		}

		public VendorTreeNodeDescription(string id, int index, Func<InventoryItemDescription> itemFunc)
			: base(null, 0)
		{
		}
	}
}
