using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Afk
{
	[BinarySerializable]
	public class AfkConfig
	{
		[CompilerGenerated]
		private readonly long _003CAfkTimeToLeave_003Ek__BackingField;

		public long AfkTimeToLeave
		{
			[CompilerGenerated]
			get
			{
				return _003CAfkTimeToLeave_003Ek__BackingField;
			}
		}

		public AfkConfig(long afkTimeToLeave)
		{
		}
	}
}
