using System;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Inventory
{
	[BinarySerializable]
	public class InventoryItemWithAmount
	{
		[CompilerGenerated]
		private readonly int _003CAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CDescriptionFunc_003Ek__BackingField;

		public int Amount
		{
			[CompilerGenerated]
			get
			{
				return _003CAmount_003Ek__BackingField;
			}
		}

		public Func<InventoryItemDescription> DescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription Description
		{
			get
			{
				return null;
			}
		}

		public InventoryItemWithAmount(Func<InventoryItemDescription> descriptionFunc, int amount)
		{
		}

		public static InventoryItemWithAmount New(InventoryItemDescription description, int amount)
		{
			return null;
		}

		public static InventoryItemWithAmount New(InventoryItemDescription description)
		{
			return null;
		}
	}
}
