using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Clan
{
	[BinarySerializable]
	public class ClanNameConfig
	{
		[CompilerGenerated]
		private readonly int _003CMinLength_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxLength_003Ek__BackingField;

		public int MinLength
		{
			[CompilerGenerated]
			get
			{
				return _003CMinLength_003Ek__BackingField;
			}
		}

		public int MaxLength
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxLength_003Ek__BackingField;
			}
		}

		public ClanNameConfig(int minLength, int maxLength)
		{
		}

		public bool Validate(string name)
		{
			return false;
		}
	}
}
