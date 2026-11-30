using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Game.Global.UI.SkinCenter
{
	public class CharacterColorTabDescription : EnumItem
	{
		private static readonly Enum<CharacterColorTabDescription> _enum;

		public static readonly CharacterColorTabDescription HairColor;

		public static readonly CharacterColorTabDescription HairExtraColor;

		public static readonly CharacterColorTabDescription BeardColor;

		public static readonly CharacterColorTabDescription BeardExtraColor;

		public static readonly CharacterColorTabDescription SkinColor;

		public static readonly CharacterColorTabDescription EyeColor;

		public static readonly CharacterColorTabDescription FHairColor;

		public static readonly CharacterColorTabDescription FHairExtraColor;

		public static readonly CharacterColorTabDescription FSkinColor;

		public static readonly CharacterColorTabDescription FEyeColor;

		public static readonly CharacterColorTabDescription FMakeupEyeColor;

		public static readonly CharacterColorTabDescription FMakeupLipColor;

		public static readonly CharacterColorTabDescription EyebrowsColor;

		public static readonly CharacterColorTabDescription FEyebrowsColor;

		public static ReadOnlyEnum<CharacterColorTabDescription> Enum
		{
			get
			{
				return null;
			}
		}

		private CharacterColorTabDescription(string id)
			: base(null, 0)
		{
		}
	}
}
