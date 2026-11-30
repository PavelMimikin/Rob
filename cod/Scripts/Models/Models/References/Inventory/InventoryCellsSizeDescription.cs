using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory
{
	[BinarySerializable]
	public class InventoryCellsSizeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CLineLength_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CLinesCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsClient_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<InventorySlotDescription> _003CSlots_003Ek__BackingField;

		public int LineLength
		{
			[CompilerGenerated]
			get
			{
				return _003CLineLength_003Ek__BackingField;
			}
		}

		public int LinesCount
		{
			[CompilerGenerated]
			get
			{
				return _003CLinesCount_003Ek__BackingField;
			}
		}

		public bool IsClient
		{
			[CompilerGenerated]
			get
			{
				return _003CIsClient_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<InventorySlotDescription> Slots
		{
			[CompilerGenerated]
			get
			{
				return _003CSlots_003Ek__BackingField;
			}
		}

		public InventoryCellsSizeDescription(string id, int index, int lineLength, int linesCount, bool isClient)
			: base(null, 0)
		{
		}

		public ValueTuple<int, int> IndexToCoordinates(int index)
		{
			return default(ValueTuple<int, int>);
		}

		public int CoordinatesToIndex(int x, int y)
		{
			return 0;
		}
	}
}
