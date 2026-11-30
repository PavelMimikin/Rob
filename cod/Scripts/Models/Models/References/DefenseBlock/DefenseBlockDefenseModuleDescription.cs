using System;
using System.Runtime.CompilerServices;
using Framework.Replication.EnumItem;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.DefenseBlock
{
	[BinarySerializable]
	public class DefenseBlockDefenseModuleDescription : EnumItem
	{
		[CompilerGenerated]
		private readonly int _003CDefensePoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CItemFunc_003Ek__BackingField;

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

		public DefenseBlockDefenseModuleDescription(string id, int index, int defensePoints, Func<InventoryItemDescription> itemFunc)
			: base(null, 0)
		{
		}

		public InventoryItemDescription GetItem()
		{
			return null;
		}
	}
}
