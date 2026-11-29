using System.Collections.Generic;

namespace DevToDev.Analytics.Parameters;

internal static class SDKInfo
{
	public static string PersistentDataPath { get; }

	public static string ActiveUserID { get; set; }

	public static string AppKey { get; set; }

	public static bool? UserCounting { get; set; }

	public static bool? IsDefaultUser { get; set; }

	public static List<string> Users { get; set; }

	static SDKInfo()
	{
	}
}
