using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.LootNode
{
	[BinarySerializable]
	public class LootNodeLootDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CStepsAmountFrom_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CStepsAmountTo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CStepItemAmountFrom_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CStepItemAmountTo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CItemFunc_003Ek__BackingField;

		public int StepsAmountFrom
		{
			[CompilerGenerated]
			get
			{
				return _003CStepsAmountFrom_003Ek__BackingField;
			}
		}

		public int StepsAmountTo
		{
			[CompilerGenerated]
			get
			{
				return _003CStepsAmountTo_003Ek__BackingField;
			}
		}

		public int StepItemAmountFrom
		{
			[CompilerGenerated]
			get
			{
				return _003CStepItemAmountFrom_003Ek__BackingField;
			}
		}

		public int StepItemAmountTo
		{
			[CompilerGenerated]
			get
			{
				return _003CStepItemAmountTo_003Ek__BackingField;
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

		public LootNodeLootDescription(string id, int index, int stepsAmountFrom, int stepsAmountTo, Func<InventoryItemDescription> itemFunc, int stepItemAmountFrom, int stepItemAmountTo)
			: base(null, 0)
		{
		}
	}
}
