using System.Diagnostics;
using Game.Start;

namespace Game.ClientBuildInspector
{
	public static class ClientBuildInspectorReportExtensions
	{
		private static readonly bool _isEncryptionEnabled;

		private const string _directoryName = "ClientBuildInspector";

		private const string _plainExtension = "txt";

		private const string _encryptedExtension = "cbi";

		private const string _privateKeyPathPrefsKey = "ClientBuildInspector.PrivateKeyPath";

		private static Options _options;

		public static string DirectoryPath
		{
			get
			{
				return null;
			}
		}

		[Conditional("UNITY_EDITOR")]
		public static void Init(Options options)
		{
		}

		public static void Save(string report, string publicKeyXml)
		{
		}
	}
}
