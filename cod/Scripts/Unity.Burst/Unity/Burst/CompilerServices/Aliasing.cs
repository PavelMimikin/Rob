using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Unity.Burst.CompilerServices
{
	public static class Aliasing
	{
		public unsafe static void ExpectAliased(void* a, void* b)
		{
		}

		public static void ExpectAliased<A, B>([In][IsReadOnly] ref A a, [In][IsReadOnly] ref B b) where A : struct where B : struct
		{
		}

		public unsafe static void ExpectAliased<B>(void* a, [In][IsReadOnly] ref B b) where B : struct
		{
		}

		public unsafe static void ExpectAliased<A>([In][IsReadOnly] ref A a, void* b) where A : struct
		{
		}

		public unsafe static void ExpectNotAliased(void* a, void* b)
		{
		}

		public static void ExpectNotAliased<A, B>([In][IsReadOnly] ref A a, [In][IsReadOnly] ref B b) where A : struct where B : struct
		{
		}

		public unsafe static void ExpectNotAliased<B>(void* a, [In][IsReadOnly] ref B b) where B : struct
		{
		}

		public unsafe static void ExpectNotAliased<A>([In][IsReadOnly] ref A a, void* b) where A : struct
		{
		}
	}
}
