using System;
using System.Runtime.CompilerServices;
using System.Text;
using References.Attributes;

namespace Models.References.Builder
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[BinarySerializable]
	public class DefenseBlockEntityIds : IEquatable<DefenseBlockEntityIds>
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

		public int PublicModelEntityId { get; set; }

		public int PrivateModelEntityId { get; set; }

		public DefenseBlockEntityIds(int PublicModelEntityId, int PrivateModelEntityId)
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
		public static bool operator !=(DefenseBlockEntityIds left, DefenseBlockEntityIds right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(DefenseBlockEntityIds left, DefenseBlockEntityIds right)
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
		public virtual bool Equals(DefenseBlockEntityIds other)
		{
			return false;
		}

		[CompilerGenerated]
		protected DefenseBlockEntityIds(DefenseBlockEntityIds original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int PublicModelEntityId, out int PrivateModelEntityId)
		{
			PublicModelEntityId = default(int);
			PrivateModelEntityId = default(int);
		}
	}
}
