using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices
{
	public sealed class Common
	{
		public const string LIBRARY_NAME = "EOSSDK-Win64-Shipping";

		public const CallingConvention LIBRARY_CALLING_CONVENTION = CallingConvention.Cdecl;

		public const int EPICACCOUNTID_MAX_LENGTH = 32;

		public const ulong INVALID_NOTIFICATIONID = 0uL;

		public static readonly Utf8String IPT_UNKNOWN;

		public const int OPT_EPIC = 100;

		public const int OPT_UNKNOWN = 0;

		public const int PRODUCTUSERID_MAX_LENGTH = 32;

		public const int WINDOWS_STEAM_OPT = 4000;

		public static Result ToString(ArraySegment<byte> byteArray, out Utf8String outBuffer)
		{
			outBuffer = null;
			return Result.Success;
		}

		public static Utf8String ToString(ArraySegment<byte> byteArray)
		{
			return null;
		}

		public static bool IsOperationComplete(Result result)
		{
			return false;
		}

		public static Utf8String ToString(Result result)
		{
			return null;
		}
	}
}
