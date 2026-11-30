using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Character.Customizer
{
	public class CharacterSexDescription : EnumItem
	{
		private static readonly Enum<CharacterSexDescription> _enum;

		[CompilerGenerated]
		private static readonly CharacterSexDescription _003CMale_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CharacterSexDescription _003CFemale_003Ek__BackingField;

		public static ReadOnlyEnum<CharacterSexDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CharacterSexDescription Male
		{
			[CompilerGenerated]
			get
			{
				return _003CMale_003Ek__BackingField;
			}
		}

		public static CharacterSexDescription Female
		{
			[CompilerGenerated]
			get
			{
				return _003CFemale_003Ek__BackingField;
			}
		}

		public CharacterSexDescription(string id)
			: base(null, 0)
		{
		}
	}
}
