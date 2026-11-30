using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utils.FrameStatistic
{
	[Serializable]
	public class LogTableDrawer
	{
		[Header("Console Logging Settings")]
		public bool logToConsole;

		public Color logColor;

		public bool showTimestamp;

		public string timestampFormat;

		public string separator;

		public string measurementPrefix;

		[SerializeField]
		[HideInInspector]
		private bool logToFile;

		[SerializeField]
		[HideInInspector]
		private string logFileName;

		[SerializeField]
		[HideInInspector]
		private bool appendToFile;

		private int _measurementCounter;

		private string _logFilePath;

		private List<string> _sessionLogs;

		private bool _sessionStarted;

		public void Initialize()
		{
		}

		private void InitializeFileLogging()
		{
		}

		private void StartSession()
		{
		}

		private void WriteToFile(string message)
		{
		}

		public void LogMetrics(List<MetricBase> metrics)
		{
		}

		private string FormatMetricsMessage(List<MetricBase> metrics)
		{
			return null;
		}

		private string GetAggregationDisplayName(MetricAggregation aggregation)
		{
			return null;
		}

		public void SaveLogsToFile()
		{
		}

		public void OpenLogFolder(string filePath = null)
		{
		}

		public void DeleteLogFile()
		{
		}
	}
}
