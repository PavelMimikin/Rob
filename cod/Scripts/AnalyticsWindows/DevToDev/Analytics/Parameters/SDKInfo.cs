using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace DevToDev.Analytics.Parameters
{
	internal static class SDKInfo
	{
		[CompilerGenerated]
		private static readonly string _003CPersistentDataPath_003Ek__BackingField;

		public static string PersistentDataPath
		{
			[CompilerGenerated]
			get
			{
				return _003CPersistentDataPath_003Ek__BackingField;
			}
		}

		public static string ActiveUserID { get; set; }

		public static string AppKey { get; set; }

		public static bool? UserCounting { get; set; }

		public static bool? IsDefaultUser { get; set; }

		public static List<string> Users { get; set; }

		static SDKInfo()
		{
		}
	}
}
