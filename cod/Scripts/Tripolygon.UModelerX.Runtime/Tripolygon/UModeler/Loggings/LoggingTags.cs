using System.Collections.Generic;

namespace Tripolygon.UModeler.Loggings
{
	public static class LoggingTags
	{
		private static string tagText;

		private static bool isTagsEnabled;

		private static HashSet<string> tagHash;

		private static string[] tags;

		public static string Tag
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string[] Tags
		{
			get
			{
				return null;
			}
		}

		public static bool IsTagsEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool Contains(string[] tags)
		{
			return false;
		}

		private static void UpdateHash()
		{
		}
	}
}
