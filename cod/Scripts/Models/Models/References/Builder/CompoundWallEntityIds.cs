using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Door;

namespace Models.References.Builder
{
	public class CompoundWallEntityIds : IEquatable<CompoundWallEntityIds>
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

		public IReadOnlyDictionary<CompoundWallDoorSlotDescription, int> DoorIds { get; set; }

		public DefenseBlockEntityIds DefenseBlockEntityIds { get; set; }

		public CompoundWallEntityIds(IReadOnlyDictionary<CompoundWallDoorSlotDescription, int> DoorIds, DefenseBlockEntityIds DefenseBlockEntityIds)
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
		public static bool operator !=(CompoundWallEntityIds left, CompoundWallEntityIds right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(CompoundWallEntityIds left, CompoundWallEntityIds right)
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
		public virtual bool Equals(CompoundWallEntityIds other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CompoundWallEntityIds([System.Runtime.CompilerServices.Nullable(1)] CompoundWallEntityIds original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IReadOnlyDictionary<CompoundWallDoorSlotDescription, int> DoorIds, out DefenseBlockEntityIds DefenseBlockEntityIds)
		{
			DoorIds = null;
			DefenseBlockEntityIds = null;
		}
	}
}
