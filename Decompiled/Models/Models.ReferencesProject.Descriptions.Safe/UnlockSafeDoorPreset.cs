namespace Models.ReferencesProject.Descriptions.Safe;

public class UnlockSafeDoorPreset
{
	public int RequiredPlayersCount { get; }

	public static UnlockSafeDoorPreset Default { get; }

	public static UnlockSafeDoorPreset Night { get; }

	private UnlockSafeDoorPreset(int requiredPlayersCount)
	{
	}
}
