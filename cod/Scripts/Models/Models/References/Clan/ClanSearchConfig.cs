using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Clan
{
	[BinarySerializable]
	public class ClanSearchConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxResultCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceDescription _003CResourceDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMinLength_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxLength_003Ek__BackingField;

		public int MaxResultCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxResultCount_003Ek__BackingField;
			}
		}

		public ExpiringResourceDescription ResourceDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CResourceDescription_003Ek__BackingField;
			}
		}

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

		public ClanSearchConfig(int maxResultCount, ExpiringResourceDescription resourceDescription, int minLength, int maxLength)
		{
		}

		public bool Validate(string name)
		{
			return false;
		}
	}
}
