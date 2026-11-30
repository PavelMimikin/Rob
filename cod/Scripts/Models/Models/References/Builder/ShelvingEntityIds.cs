using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.CargoInventory;

namespace Models.References.Builder
{
	public class ShelvingEntityIds : IEquatable<ShelvingEntityIds>
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public int ModelEntityId { get; set; }

		public IReadOnlyDictionary<CargoInventorySlotDescription, int> SlotEntityIds { get; set; }

		public ShelvingEntityIds(int ModelEntityId, IReadOnlyDictionary<CargoInventorySlotDescription, int> SlotEntityIds)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(ShelvingEntityIds left, ShelvingEntityIds right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ShelvingEntityIds left, ShelvingEntityIds right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(ShelvingEntityIds other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ShelvingEntityIds([System.Runtime.CompilerServices.Nullable(1)] ShelvingEntityIds original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int ModelEntityId, out IReadOnlyDictionary<CargoInventorySlotDescription, int> SlotEntityIds)
		{
			ModelEntityId = default(int);
			SlotEntityIds = null;
		}
	}
}
