namespace Models.Models.LaunderingRules;

public readonly struct LaunderingState(int dirtyAmount, int cleanAmount, long lastTickTs)
{
	public int DirtyAmount { get; } = 0;

	public int CleanAmount { get; } = 0;

	public long LastTickTs { get; } = 0L;
}
