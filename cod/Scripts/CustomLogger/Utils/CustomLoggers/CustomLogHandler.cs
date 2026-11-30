using System;
using UnityEngine;

namespace Utils.CustomLoggers
{
	public class CustomLogHandler : ILogHandler
	{
		private readonly int _mainThreadId;

		private readonly ILogHandler _defaultHandler;

		public CustomLogHandler(ILogHandler defaultHandler)
		{
		}

		public void LogFormat(LogType logType, Object context, string format, params object[] args)
		{
		}

		public void LogException(Exception exception, Object context)
		{
		}
	}
}
