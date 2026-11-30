using System;
using System.Runtime.CompilerServices;

namespace Framework.Value.Values
{
	[NullableContext(1)]
	[Nullable(new byte[] { 0, 1 })]
	public abstract class FormattableValue<T> : StructValue<T> where T : IEquatable<T>, IFormattable
	{
		protected FormattableValue(T value)
			: base(default(T))
		{
		}

		public override string AsString()
		{
			return null;
		}
	}
}
