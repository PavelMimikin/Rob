using System;
using System.Runtime.CompilerServices;

namespace Framework.Value.Values
{
	[NullableContext(1)]
	[Nullable(new byte[] { 0, 1 })]
	public abstract class EquatableValue<T> : PrimitiveValue<T> where T : IEquatable<T>
	{
		protected EquatableValue(T value)
			: base(default(T))
		{
		}

		[NullableContext(2)]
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
