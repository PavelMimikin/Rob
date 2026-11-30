using System;
using System.Runtime.CompilerServices;

namespace Framework.Core.Maybe
{
	public static class Maybe
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		public static Maybe<T> Just<T>(T value)
		{
			return default(Maybe<T>);
		}
	}
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[IsReadOnly]
	public struct Maybe<T> : IEquatable<Maybe<T>>
	{
		private readonly T _value;

		[CompilerGenerated]
		private readonly bool _003CIsJust_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
		public static Maybe<T> Nothing
		{
			get
			{
				return default(Maybe<T>);
			}
		}

		public T AsJust
		{
			get
			{
				return default(T);
			}
		}

		public bool IsNothing
		{
			get
			{
				return false;
			}
		}

		public bool IsJust
		{
			[CompilerGenerated]
			get
			{
				return _003CIsJust_003Ek__BackingField;
			}
		}

		private Maybe(T value)
		{
			_value = default(T);
			_003CIsJust_003Ek__BackingField = false;
		}

		public static Maybe<T> Just(T value)
		{
			return default(Maybe<T>);
		}

		public bool Equals([System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })] Maybe<T> other)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public override string ToString()
		{
			return null;
		}

		public static bool operator ==([System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })] Maybe<T> first, [System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })] Maybe<T> second)
		{
			return false;
		}

		public static bool operator !=([System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })] Maybe<T> first, [System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })] Maybe<T> second)
		{
			return false;
		}
	}
}
