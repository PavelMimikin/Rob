using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Clan
{
	[BinarySerializable]
	public class ClanTagConfig
	{
		[CompilerGenerated]
		private readonly int _003CLength_003Ek__BackingField;

		public int Length
		{
			[CompilerGenerated]
			get
			{
				return _003CLength_003Ek__BackingField;
			}
		}

		public ClanTagConfig(int length)
		{
		}

		public bool Validate(string tag)
		{
			return false;
		}
	}
}
