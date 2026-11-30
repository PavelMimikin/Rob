using System;
using System.Collections.Generic;

namespace DevToDev.Analytics.Storages.Data
{
	[Serializable]
	internal class AppConfigRecord
	{
		public bool UserCounting { get; set; }

		public string ActiveUser { get; set; }

		public Dictionary<string, int> Users { get; set; }
	}
}
