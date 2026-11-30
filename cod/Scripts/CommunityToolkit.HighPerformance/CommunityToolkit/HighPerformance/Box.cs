using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance
{
	[DebuggerDisplay("{ToString(),raw}")]
	public sealed class Box<T> where T : struct
	{
		private Box()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(1)]
		public static Box<T> GetFrom(object obj)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(1)]
		public static Box<T> DangerousGetFrom(object obj)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(1)]
		public static bool TryGetFrom(object obj, [Nullable(new byte[] { 2, 0 })][NotNullWhen(true)] out Box<T> box)
		{
			box = null;
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static implicit operator T([Nullable(new byte[] { 1, 0 })] Box<T> box)
		{
			return default(T);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static implicit operator Box<T>(T value)
		{
			return null;
		}

		[NullableContext(1)]
		public override string ToString()
		{
			return null;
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

		private static void ThrowInvalidCastExceptionForGetFrom()
		{
		}
	}
}
