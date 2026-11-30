using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using References.Attributes;

namespace Models.References
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[BinarySerializable]
	public class TerrainCarveZoneDescription : IEquatable<TerrainCarveZoneDescription>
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

		public Vector2 Position { get; set; }

		public Vector2 BasisX { get; set; }

		public Vector2 BasisZ { get; set; }

		public Vector2 Size { get; set; }

		public TerrainCarveZoneDescription(Vector2 Position, Vector2 BasisX, Vector2 BasisZ, Vector2 Size)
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
		public static bool operator !=(TerrainCarveZoneDescription left, TerrainCarveZoneDescription right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(TerrainCarveZoneDescription left, TerrainCarveZoneDescription right)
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
		public virtual bool Equals(TerrainCarveZoneDescription other)
		{
			return false;
		}

		[CompilerGenerated]
		protected TerrainCarveZoneDescription(TerrainCarveZoneDescription original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out Vector2 Position, out Vector2 BasisX, out Vector2 BasisZ, out Vector2 Size)
		{
			Position = default(Vector2);
			BasisX = default(Vector2);
			BasisZ = default(Vector2);
			Size = default(Vector2);
		}
	}
}
