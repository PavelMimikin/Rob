using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Models.References.BuildingLoot
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class BuildingLootEntityIds : IEquatable<BuildingLootEntityIds>
	{
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public int ModelEntityId { get; set; }

		public int InventoryEntityId { get; set; }

		public BuildingLootEntityIds(int ModelEntityId, int InventoryEntityId)
		{
		}

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(BuildingLootEntityIds left, BuildingLootEntityIds right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(BuildingLootEntityIds left, BuildingLootEntityIds right)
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
		public virtual bool Equals(BuildingLootEntityIds other)
		{
			return false;
		}

		[CompilerGenerated]
		protected BuildingLootEntityIds(BuildingLootEntityIds original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int ModelEntityId, out int InventoryEntityId)
		{
			ModelEntityId = default(int);
			InventoryEntityId = default(int);
		}
	}
}
