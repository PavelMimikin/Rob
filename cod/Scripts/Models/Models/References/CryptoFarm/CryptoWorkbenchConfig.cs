using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.CryptoFarm
{
	[BinarySerializable]
	public class CryptoWorkbenchConfig
	{
		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003COutputItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CBrokenCardFunc_003Ek__BackingField;

		public int OutputItemStackSize
		{
			get
			{
				return 0;
			}
		}

		public Func<InventoryItemDescription> OutputItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003COutputItemFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription OutputItem
		{
			get
			{
				return null;
			}
		}

		public Func<InventoryItemDescription> BrokenCardFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CBrokenCardFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription BrokenCard
		{
			get
			{
				return null;
			}
		}

		public CryptoWorkbenchConfig(Func<InventoryItemDescription> outputItemFunc, Func<InventoryItemDescription> brokenCardFunc)
		{
		}
	}
}
