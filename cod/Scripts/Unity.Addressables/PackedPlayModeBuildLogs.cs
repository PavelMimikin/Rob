using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PackedPlayModeBuildLogs
{
	[Serializable]
	public struct RuntimeBuildLog
	{
		public LogType Type;

		public string Message;

		public RuntimeBuildLog(LogType type, string message)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			Type = (LogType)0;
			Message = null;
		}
	}

	[SerializeField]
	private List<RuntimeBuildLog> m_RuntimeBuildLogs;

	public List<RuntimeBuildLog> RuntimeBuildLogs
	{
		get
		{
			return null;
		}
		set
		{
		}
	}
}
