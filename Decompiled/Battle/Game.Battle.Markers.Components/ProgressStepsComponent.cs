namespace Game.Battle.Markers.Components;

public sealed class ProgressStepsComponent
{
	public long EndTs { get; set; }

	public int Step { get; set; }

	public int MaxSteps { get; }

	public long PerStepTs { get; }

	public ProgressStepsComponent(long endTs, int currentStep, int maxSteps, long perStepTs)
	{
	}
}
