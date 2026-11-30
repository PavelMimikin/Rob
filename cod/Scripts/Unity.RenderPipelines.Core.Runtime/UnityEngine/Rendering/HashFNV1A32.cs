using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering
{
	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
	internal struct HashFNV1A32
	{
		private const uint k_Prime = 16777619u;

		private const uint k_OffsetBasis = 2166136261u;

		private uint m_Hash;

		public int value
		{
			get
			{
				return 0;
			}
		}

		public static HashFNV1A32 Create()
		{
			return default(HashFNV1A32);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Append([In][IsReadOnly] ref int input)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Append([In][IsReadOnly] ref uint input)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Append([In][IsReadOnly] ref bool input)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Append([In][IsReadOnly] ref float input)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Append([In][IsReadOnly] ref double input)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Append([In][IsReadOnly] ref Vector2 input)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Append([In][IsReadOnly] ref Vector3 input)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Append([In][IsReadOnly] ref Vector4 input)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Append<T>(T input) where T : struct
		{
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
