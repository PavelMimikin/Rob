using System;
using System.Runtime.CompilerServices;
using System.Text;
using References.Attributes;

namespace Models.References.Grenade.GrenadeDamage
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[BinarySerializable]
	public class GrenadeDamageInterval : IEquatable<GrenadeDamageInterval>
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

		public float Length { get; set; }

		public int Damage { get; set; }

		public GrenadeDamageInterval(float Length, int Damage)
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
		public static bool operator !=(GrenadeDamageInterval left, GrenadeDamageInterval right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(GrenadeDamageInterval left, GrenadeDamageInterval right)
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
		public virtual bool Equals(GrenadeDamageInterval other)
		{
			return false;
		}

		[CompilerGenerated]
		protected GrenadeDamageInterval(GrenadeDamageInterval original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out float Length, out int Damage)
		{
			Length = default(float);
			Damage = default(int);
		}
	}
}
