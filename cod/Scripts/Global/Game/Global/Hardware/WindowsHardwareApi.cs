using System;
using System.Runtime.InteropServices;

namespace Game.Global.Hardware
{
	public static class WindowsHardwareApi
	{
		private const uint _avx2Feature = 40u;

		private const uint _regStringFlag = 34u;

		private const uint _regBinaryFlag = 8u;

		private const int _successCode = 0;

		private const string _processorKey = "HARDWARE\\DESCRIPTION\\System\\CentralProcessor\\0";

		private const string _biosKey = "HARDWARE\\DESCRIPTION\\System\\BIOS";

		private static readonly UIntPtr _localMachine;

		public static bool HasAvx2()
		{
			return false;
		}

		public static string ReadProcessorString(string valueName)
		{
			return null;
		}

		public static string ReadBiosString(string valueName)
		{
			return null;
		}

		public static uint ReadMicrocodeRevision()
		{
			return 0u;
		}

		private static string ReadString(string subKey, string valueName)
		{
			return null;
		}

		private static byte[] ReadBinary(string subKey, string valueName)
		{
			return null;
		}

		private static byte[] ReadValue(string subKey, string valueName, uint typeFlag)
		{
			return null;
		}

		[PreserveSig]
		private static extern bool IsProcessorFeaturePresent(uint processorFeature);

		[PreserveSig]
		private static extern int RegGetValue(UIntPtr key, string subKey, string valueName, uint flags, IntPtr type, byte[] data, ref uint dataSize);
	}
}
