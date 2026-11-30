using System;
using System.Runtime.CompilerServices;
using Framework.Replication.EnumItem;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.DefenseBlock
{
	[BinarySerializable]
	public class DefenseBlockSpecialModuleDescription : EnumItem
	{
		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<DefenseBlockSpecialModuleTypeDescription> _003CTypeFunc_003Ek__BackingField;

		public Func<InventoryItemDescription> ItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CItemFunc_003Ek__BackingField;
			}
		}

		public Func<DefenseBlockSpecialModuleTypeDescription> TypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTypeFunc_003Ek__BackingField;
			}
		}

		public DefenseBlockSpecialModuleTypeDescription Type
		{
			get
			{
				return null;
			}
		}

		public DefenseBlockSpecialModuleDescription(string id, int index, Func<InventoryItemDescription> itemFunc, Func<DefenseBlockSpecialModuleTypeDescription> typeFunc)
			: base(null, 0)
		{
		}

		public InventoryItemDescription GetItem()
		{
			return null;
		}
	}
}
