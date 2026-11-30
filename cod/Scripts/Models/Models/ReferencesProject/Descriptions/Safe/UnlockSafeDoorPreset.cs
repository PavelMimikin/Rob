using System.Runtime.CompilerServices;

namespace Models.ReferencesProject.Descriptions.Safe
{
	public class UnlockSafeDoorPreset
	{
		[CompilerGenerated]
		private readonly int _003CRequiredPlayersCount_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UnlockSafeDoorPreset _003CDefault_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UnlockSafeDoorPreset _003CNight_003Ek__BackingField;

		public int RequiredPlayersCount
		{
			[CompilerGenerated]
			get
			{
				return _003CRequiredPlayersCount_003Ek__BackingField;
			}
		}

		public static UnlockSafeDoorPreset Default
		{
			[CompilerGenerated]
			get
			{
				return _003CDefault_003Ek__BackingField;
			}
		}

		public static UnlockSafeDoorPreset Night
		{
			[CompilerGenerated]
			get
			{
				return _003CNight_003Ek__BackingField;
			}
		}

		private UnlockSafeDoorPreset(int requiredPlayersCount)
		{
		}
	}
}
