using System.Reflection;

namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal
{
	public static class AutomataKeyGen
	{
		public delegate ulong PointerDelegate<T>(ref T p, ref int rest);

		private static MethodInfo dynamicGetKeyMethod;

		private static readonly object gate;

		private static DynamicAssembly dynamicAssembly;

		public static MethodInfo GetGetKeyMethod()
		{
			return null;
		}

		public static ulong GetKeySafe(byte[] bytes, ref int offset, ref int rest)
		{
			return 0uL;
		}
	}
}
