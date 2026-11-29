using UnityEngine;

namespace AK.Wwise.Unity.Logging;

public class WwiseLoggerSettings : ScriptableObject
{
	[SerializeField]
	private LogLevel m_logLevel;

	private static WwiseLoggerSettings _instance;

	private static string path;

	private static string WwiseResources => null;

	public static WwiseLoggerSettings Instance => null;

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
