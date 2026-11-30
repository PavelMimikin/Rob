using UnityEngine;

namespace AK.Wwise.Unity.Logging
{
	public class WwiseLoggerSettings : ScriptableObject
	{
		[SerializeField]
		private LogLevel m_logLevel;

		private static WwiseLoggerSettings _instance;

		private static string path;

		private static string WwiseResources
		{
			get
			{
				return null;
			}
		}

		public static WwiseLoggerSettings Instance
		{
			get
			{
				return null;
			}
		}

		public LogLevel LogLevel
		{
			get
			{
				return LogLevel.None;
			}
			set
			{
			}
		}
	}
}
