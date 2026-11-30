using System.Runtime.CompilerServices;

namespace System.Text
{
	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
	internal struct ValueStringBuilder
	{
		private char[] _arrayToReturnToPool;

		private Span<char> _chars;

		private int _pos;

		public int Length
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int Capacity
		{
			get
			{
				return 0;
			}
		}

		public ref char this[int index]
		{
			get
			{
				throw null;
			}
		}

		public Span<char> RawChars
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Span<char>);
			}
		}

		public ValueStringBuilder(Span<char> initialBuffer)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			_arrayToReturnToPool = null;
			_chars = default(Span<char>);
			_pos = 0;
		}

		public ValueStringBuilder(int initialCapacity)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			_arrayToReturnToPool = null;
			_chars = default(Span<char>);
			_pos = 0;
		}

		public void EnsureCapacity(int capacity)
		{
		}

		public ref char GetPinnableReference()
		{
			throw null;
		}

		public ref char GetPinnableReference(bool terminate)
		{
			throw null;
		}

		public override string ToString()
		{
			return null;
		}

		public ReadOnlySpan<char> AsSpan(bool terminate)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<char>);
		}

		public ReadOnlySpan<char> AsSpan()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<char>);
		}

		public ReadOnlySpan<char> AsSpan(int start)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<char>);
		}

		public ReadOnlySpan<char> AsSpan(int start, int length)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<char>);
		}

		public bool TryCopyTo(Span<char> destination, out int charsWritten)
		{
			charsWritten = default(int);
			return false;
		}

		public void Insert(int index, char value, int count)
		{
		}

		public void Insert(int index, string s)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Append(char c)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Append(string s)
		{
		}

		private void AppendSlow(string s)
		{
		}

		public void Append(char c, int count)
		{
		}

		public unsafe void Append(char* value, int length)
		{
		}

		public void Append(ReadOnlySpan<char> value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Span<char> AppendSpan(int length)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<char>);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private void GrowAndAppend(char c)
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private void Grow(int additionalCapacityBeyondPos)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Dispose()
		{
		}
	}
}
