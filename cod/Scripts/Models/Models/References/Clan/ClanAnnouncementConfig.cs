using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Clan
{
	[BinarySerializable]
	public class ClanAnnouncementConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxLength_003Ek__BackingField;

		public int MaxLength
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxLength_003Ek__BackingField;
			}
		}

		public ClanAnnouncementConfig(int maxLength)
		{
		}
	}
}
