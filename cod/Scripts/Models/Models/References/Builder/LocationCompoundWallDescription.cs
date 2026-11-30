using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.MathUtils;
using Models.References.DefenseBlock;
using Models.References.Door;

namespace Models.References.Builder
{
	public class LocationCompoundWallDescription : IEquatable<LocationCompoundWallDescription>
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

		public IReadOnlyDictionary<CompoundWallDoorSlotDescription, LocationBuilderDoorDescription> Doors { get; set; }

		public IReadOnlyList<OBB> Obbs { get; set; }

		public AABB Aabb { get; set; }

		public LocationDefenseBlockDescription DefenseBlockDescription { get; set; }

		public LocationCompoundWallDescription(IReadOnlyDictionary<CompoundWallDoorSlotDescription, LocationBuilderDoorDescription> Doors, IReadOnlyList<OBB> Obbs, AABB Aabb, LocationDefenseBlockDescription DefenseBlockDescription)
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
		public static bool operator !=(LocationCompoundWallDescription left, LocationCompoundWallDescription right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(LocationCompoundWallDescription left, LocationCompoundWallDescription right)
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
		public virtual bool Equals(LocationCompoundWallDescription other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LocationCompoundWallDescription([System.Runtime.CompilerServices.Nullable(1)] LocationCompoundWallDescription original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IReadOnlyDictionary<CompoundWallDoorSlotDescription, LocationBuilderDoorDescription> Doors, out IReadOnlyList<OBB> Obbs, out AABB Aabb, out LocationDefenseBlockDescription DefenseBlockDescription)
		{
			Doors = null;
			Obbs = null;
			Aabb = default(AABB);
			DefenseBlockDescription = null;
		}
	}
}
