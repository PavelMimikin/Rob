using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Text
{
	[IsReadOnly]
	[DebuggerDisplay("{DebuggerDisplay,nq}")]
	internal struct Rune : IComparable, IComparable<System.Text.Rune>, IEquatable<System.Text.Rune>
	{
		private readonly uint _value;

		public bool IsAscii
		{
			get
			{
				return false;
			}
		}

		public bool IsBmp
		{
			get
			{
				return false;
			}
		}

		public int Value
		{
			get
			{
				return 0;
			}
		}

		public Rune(int value)
		{
			_value = 0u;
		}

		[CLSCompliant(false)]
		public Rune(uint value)
		{
			_value = 0u;
		}

		public static bool operator ==(System.Text.Rune left, System.Text.Rune right)
		{
			return false;
		}

		public int CompareTo(System.Text.Rune other)
		{
			return 0;
		}

		public override bool Equals([System.Diagnostics.CodeAnalysis.NotNullWhen(true)] object obj)
		{
			return false;
		}

		public bool Equals(System.Text.Rune other)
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

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool TryEncodeToUtf8(Span<byte> destination, out int bytesWritten)
		{
			bytesWritten = default(int);
			return false;
		}

		private static bool TryEncodeToUtf8(System.Text.Rune value, Span<byte> destination, out int bytesWritten)
		{
			bytesWritten = default(int);
			return false;
		}

		int IComparable.CompareTo(object obj)
		{
			return 0;
		}
	}
}
