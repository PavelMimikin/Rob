using System.Collections.Generic;

namespace Game.Global.Models;

public class ConnectGameLoggerModel
{
	private readonly Dictionary<ConnectStep, int> _stepsCounter;

	private readonly Dictionary<ConnectStep, LinkedList<(int counter, string log, object[] args)>> _stepsLogs;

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

	private void AddLog(LinkedList<(int counter, string log, object[] args)> logs, string log, params object[] args)
	{
	}

	public string GetLogString()
	{
		return null;
	}
}
