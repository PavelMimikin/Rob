using System;
using System.Runtime.InteropServices;

namespace Game.Global.Analytics.Tpm.Native
{
	internal static class TpmNativeMethods
	{
		public struct TpmDeviceInfo
		{
			public uint StructVersion;

			public uint TpmVersion;

			public uint TpmInterfaceType;

			public uint TpmImpRevision;
		}

		public struct TbsContextParams2
		{
			public uint Version;

			public uint Flags;
		}

		public const string PlatformCryptoProvider = "Microsoft Platform Crypto Provider";

		public const uint NCryptSilentFlag = 64u;

		public const uint CryptENotFound = 2148081668u;

		public const uint ErrorNoMoreFiles = 18u;

		public const uint TbsContextVersionTwo = 2u;

		public const uint TbsIncludeTpm20 = 4u;

		public const uint TbsCommandLocalityZero = 0u;

		public const uint TbsCommandPriorityNormal = 200u;

		public const uint TpmDeviceInfoSize = 16u;

		public const int OsVersionInfoExSize = 284;

		[PreserveSig]
		public static extern int NCryptOpenStorageProvider(out IntPtr provider, string providerName, uint flags);

		[PreserveSig]
		public static extern int NCryptGetHandleProperty(IntPtr handle, string property, out IntPtr output, uint outputSize, out uint resultSize, uint flags);

		[PreserveSig]
		public static extern int NCryptGetBytesProperty(IntPtr handle, string property, [Out] byte[] output, uint outputSize, out uint resultSize, uint flags);

		[PreserveSig]
		public static extern int NCryptFreeObject(IntPtr handle);

		[PreserveSig]
		public static extern IntPtr CertEnumCertificatesInStore(IntPtr store, IntPtr previousContext);

		[PreserveSig]
		public static extern bool CertFreeCertificateContext(IntPtr context);

		[PreserveSig]
		public static extern bool CertCloseStore(IntPtr store, uint flags);

		[PreserveSig]
		public static extern uint Tbsi_GetDeviceInfo(uint size, out TpmDeviceInfo info);

		[PreserveSig]
		public static extern uint Tbsi_Context_Create(ref TbsContextParams2 parameters, out IntPtr context);

		[PreserveSig]
		public static extern uint Tbsip_Submit_Command(IntPtr context, uint locality, uint priority, byte[] command, uint commandSize, [Out] byte[] result, ref uint resultSize);

		[PreserveSig]
		public static extern uint Tbsip_Context_Close(IntPtr context);

		[PreserveSig]
		public static extern int RtlGetVersion(IntPtr versionInformation);
	}
}
