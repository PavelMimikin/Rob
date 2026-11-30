using System;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Inventory
{
	[IsReadOnly]
	[BinarySerializable]
	public struct InventoryItemCellsSize : IEquatable<InventoryItemCellsSize>
	{
		[CompilerGenerated]
		private readonly int _003CCountX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCountY_003Ek__BackingField;

		public int CountX
		{
			[CompilerGenerated]
			get
			{
				return _003CCountX_003Ek__BackingField;
			}
		}

		public int CountY
		{
			[CompilerGenerated]
			get
			{
				return _003CCountY_003Ek__BackingField;
			}
		}

		public InventoryItemCellsSize(int countX, int countY)
		{
			_003CCountX_003Ek__BackingField = 0;
			_003CCountY_003Ek__BackingField = 0;
		}

		public bool Equals(int countX, int countY)
		{
			return false;
		}

		public bool Equals(InventoryItemCellsSize other)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
