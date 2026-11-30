using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.PersonalDisconnectTimer
{
	[BinarySerializable]
	public class PersonalDisconnectTimerConfig
	{
		[CompilerGenerated]
		private readonly long _003CPlayerLifeTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CPlayerShownLifeTime_003Ek__BackingField;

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

		public PersonalDisconnectTimerConfig(long playerLifeTime, long playerShownLifeTime)
		{
		}
	}
}
