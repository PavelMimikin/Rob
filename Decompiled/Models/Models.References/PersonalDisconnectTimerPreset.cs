namespace Models.References;

public class PersonalDisconnectTimerPreset
{
	public static readonly PersonalDisconnectTimerPreset CityShooterDevelop;

	public static readonly PersonalDisconnectTimerPreset CityShooterNight;

	public static readonly PersonalDisconnectTimerPreset CityShooterPlaytest;

	public static readonly PersonalDisconnectTimerPreset CityShooterPerformance;

	public static readonly PersonalDisconnectTimerPreset Production;

	public long PlayerLifeTime { get; }

	public long PlayerShownLifeTime { get; }

	private PersonalDisconnectTimerPreset(long playerLifeTime, long playerShownLifeTime)
	{
	}
}
