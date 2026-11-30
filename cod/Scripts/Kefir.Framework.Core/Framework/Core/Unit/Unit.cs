using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Framework.Core.Unit
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	[IsReadOnly]
	public struct Unit : IEquatable<Unit>
	{
		public static Unit unit
		{
			get
			{
				return default(Unit);
			}
		}

		public bool Equals(Unit other)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public override string ToString()
		{
			return null;
		}

		public static bool operator ==(Unit _, Unit __)
		{
			return false;
		}

		public static bool operator !=(Unit _, Unit __)
		{
			return false;
		}
	}
}
