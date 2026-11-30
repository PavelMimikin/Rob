using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Models.References.Inventory;

namespace Models.Models.InventorySlot
{
	[System.Runtime.CompilerServices.NullableContext(2)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[IsReadOnly]
	public struct InventorySlot : IEquatable<InventorySlot>
	{
		private readonly int _raw;

		private static readonly int DurabilityBits;

		private static readonly int PayloadBits;

		private static readonly int ItemBits;

		private static readonly int DurabilityShift;

		private static readonly int PayloadShift;

		private static readonly int ItemShift;

		private static readonly int DurabilityMask;

		private static readonly int PayloadMask;

		private static readonly int ItemMask;

		private static readonly int ExceptDurabilityMask;

		private static readonly int ExceptPayloadMask;

		private static readonly int ExceptItemMask;

		public int Durability
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return 0;
			}
		}

		public int Payload
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return 0;
			}
		}

		public InventoryItemDescription Item
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return null;
			}
		}

		public int Raw
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return 0;
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public InventorySlot(InventoryItemDescription item, int payload, int durability)
		{
			_raw = 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private InventorySlot(int raw)
		{
			_raw = 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public InventorySlot WithDurability(int durability)
		{
			return default(InventorySlot);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public InventorySlot WithPayload(int payload)
		{
			return default(InventorySlot);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public InventorySlot WithItem(InventoryItemDescription item)
		{
			return default(InventorySlot);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static InventorySlot FromRaw(int raw)
		{
			return default(InventorySlot);
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public override string ToString()
		{
			return null;
		}

		public bool Equals(InventorySlot other)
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

		[Conditional("DEVELOP")]
		private static void ValidatePayload(int payload)
		{
		}

		[Conditional("DEVELOP")]
		private static void ValidateDurability(int durability)
		{
		}
	}
}
