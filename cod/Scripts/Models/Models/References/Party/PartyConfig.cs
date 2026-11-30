using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Party
{
	[BinarySerializable]
	public class PartyConfig
	{
		[CompilerGenerated]
		private readonly long _003CInviteTimeout_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CReadyCheckTimeDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CShooterJoinTime_003Ek__BackingField;

		public long InviteTimeout
		{
			[CompilerGenerated]
			get
			{
				return _003CInviteTimeout_003Ek__BackingField;
			}
		}

		public long ReadyCheckTimeDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CReadyCheckTimeDuration_003Ek__BackingField;
			}
		}

		public long ShooterJoinTime
		{
			[CompilerGenerated]
			get
			{
				return _003CShooterJoinTime_003Ek__BackingField;
			}
		}

		public PartyConfig(long inviteTimeout, long readyCheckTimeDuration, long shooterJoinTime)
		{
		}
	}
}
