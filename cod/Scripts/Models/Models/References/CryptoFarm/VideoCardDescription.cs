using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CryptoFarm
{
	[BinarySerializable]
	public class VideoCardDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CResourcePoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CPower_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CItemFunc_003Ek__BackingField;

		public int ResourcePoints
		{
			[CompilerGenerated]
			get
			{
				return _003CResourcePoints_003Ek__BackingField;
			}
		}

		public int Power
		{
			[CompilerGenerated]
			get
			{
				return _003CPower_003Ek__BackingField;
			}
		}

		public bool IsBroken
		{
			get
			{
				return false;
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

		public InventoryItemDescription Item
		{
			get
			{
				return null;
			}
		}

		public VideoCardDescription(string id, int index, int resourcePoints, int power, Func<InventoryItemDescription> itemFunc)
			: base(null, 0)
		{
		}
	}
}
