using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Nickname
{
	[BinarySerializable]
	public class NicknameConfig
	{
		[CompilerGenerated]
		private readonly long _003CRenameCooldown_003Ek__BackingField;

		public long RenameCooldown
		{
			[CompilerGenerated]
			get
			{
				return _003CRenameCooldown_003Ek__BackingField;
			}
		}

		public NicknameConfig(long renameCooldown)
		{
		}
	}
}
