using System;

namespace Models.Models.InitSteps;

public class InitStep
{
	public int Score { get; }

	public Action Action { get; }

	public InitStep(int score, Action action)
	{
	}
}
