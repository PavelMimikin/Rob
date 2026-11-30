using System.Runtime.CompilerServices;

namespace Models.References
{
	public class PersonalDisconnectTimerPreset
	{
		[CompilerGenerated]
		private readonly long _003CPlayerLifeTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CPlayerShownLifeTime_003Ek__BackingField;

		public static readonly PersonalDisconnectTimerPreset CityShooterDevelop;

		public static readonly PersonalDisconnectTimerPreset CityShooterNight;

		public static readonly PersonalDisconnectTimerPreset CityShooterPlaytest;

		public static readonly PersonalDisconnectTimerPreset CityShooterPerformance;

		public static readonly PersonalDisconnectTimerPreset Production;

		public long PlayerLifeTime
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerLifeTime_003Ek__BackingField;
			}
		}

		public long PlayerShownLifeTime
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerShownLifeTime_003Ek__BackingField;
			}
		}

		private PersonalDisconnectTimerPreset(long playerLifeTime, long playerShownLifeTime)
		{
		}
	}
}
