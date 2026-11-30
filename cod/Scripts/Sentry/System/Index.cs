using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System
{
	[IsReadOnly]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal struct Index : IEquatable<Index>
	{
		private readonly int _value;

		public static Index Start
		{
			get
			{
				return default(Index);
			}
		}

		public static Index End
		{
			get
			{
				return default(Index);
			}
		}

		public int Value
		{
			get
			{
				return 0;
			}
		}

		public bool IsFromEnd
		{
			get
			{
				return false;
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Index(int value, bool fromEnd = false)
		{
			_value = 0;
		}

		private Index(int value)
		{
			_value = 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Index FromStart(int value)
		{
			return default(Index);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Index FromEnd(int value)
		{
			return default(Index);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int GetOffset(int length)
		{
			return 0;
		}

		public override bool Equals(object value)
		{
			return false;
		}

		public bool Equals(Index other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static implicit operator Index(int value)
		{
			return default(Index);
		}

		public override string ToString()
		{
			return null;
		}

		private string ToStringFromEnd()
		{
			return null;
		}
	}
}
