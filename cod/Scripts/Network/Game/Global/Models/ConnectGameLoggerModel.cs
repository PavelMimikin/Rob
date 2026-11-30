using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Game.Global.Models
{
	public class ConnectGameLoggerModel
	{
		private readonly Dictionary<ConnectStep, int> _stepsCounter;

		[TupleElementNames(new string[] { "counter", "log", "args" })]
		private readonly Dictionary<ConnectStep, LinkedList<ValueTuple<int, string, object[]>>> _stepsLogs;

		public void OnStepSuccess(ConnectStep step)
		{
		}

		public void OnStepFailed(ConnectStep step, string log, params object[] args)
		{
		}

		public void Clear()
		{
		}

		public int GetAttempts(ConnectStep step)
		{
			return 0;
		}

		private void AddLog([TupleElementNames(new string[] { "counter", "log", "args" })] LinkedList<ValueTuple<int, string, object[]>> logs, string log, params object[] args)
		{
		}

		public string GetLogString()
		{
			return null;
		}
	}
}
