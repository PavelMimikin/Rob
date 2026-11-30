using System.Runtime.CompilerServices;

namespace DevToDev.Core.Internal.Domain.Entities
{
	internal sealed class LocationEntity
	{
		[CompilerGenerated]
		private readonly string _003CName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CSource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int? _003CDifficulty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CStartTimestampInMilliseconds_003Ek__BackingField;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return _003CName_003Ek__BackingField;
			}
		}

		public string Source
		{
			[CompilerGenerated]
			get
			{
				return _003CSource_003Ek__BackingField;
			}
		}

		public int? Difficulty
		{
			[CompilerGenerated]
			get
			{
				return _003CDifficulty_003Ek__BackingField;
			}
		}

		public long StartTimestampInMilliseconds
		{
			[CompilerGenerated]
			get
			{
				return _003CStartTimestampInMilliseconds_003Ek__BackingField;
			}
		}

		public LocationEntity(string name, string source, int? difficulty, long startTimestampInMilliseconds)
		{
		}
	}
}
