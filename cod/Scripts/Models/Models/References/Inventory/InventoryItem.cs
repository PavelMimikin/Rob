using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Models.References.Inventory
{
	public class InventoryItem : IEquatable<InventoryItem>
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

		public InventoryItemDescription Description { get; set; }

		public int Count { get; set; }

		public int Ammo { get; set; }

		public int Durability { get; set; }

		public int CumulativePoints { get; set; }

		public InventoryItem(InventoryItemDescription Description, int Count, int Ammo, int Durability, int CumulativePoints)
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
		public static bool operator !=(InventoryItem left, InventoryItem right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(InventoryItem left, InventoryItem right)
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
		public virtual bool Equals(InventoryItem other)
		{
			return false;
		}

		[CompilerGenerated]
		protected InventoryItem([System.Runtime.CompilerServices.Nullable(1)] InventoryItem original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out InventoryItemDescription Description, out int Count, out int Ammo, out int Durability, out int CumulativePoints)
		{
			Description = null;
			Count = default(int);
			Ammo = default(int);
			Durability = default(int);
			CumulativePoints = default(int);
		}
	}
}
