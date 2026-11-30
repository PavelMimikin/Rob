using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Building
{
	[BinarySerializable]
	public class BuildingConfig
	{
		[CompilerGenerated]
		private readonly long _003CProlongResetTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxResetEmptyAttemptsCount_003Ek__BackingField;

		public long ProlongResetTime
		{
			[CompilerGenerated]
			get
			{
				return _003CProlongResetTime_003Ek__BackingField;
			}
		}

		public int MaxResetEmptyAttemptsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxResetEmptyAttemptsCount_003Ek__BackingField;
			}
		}

		public BuildingConfig(long prolongResetTime, int maxResetEmptyAttemptsCount)
		{
		}
	}
}
