using System;
using System.Runtime.InteropServices;

namespace Tripolygon.UModelerX.Runtime.MessagePack
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct Nil : IEquatable<Nil>
	{
		public static readonly Nil Default;

		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(Nil other)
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
	}
}
