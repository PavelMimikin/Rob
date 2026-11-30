using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.ViewDescriptions.Character;

namespace Game.Global.UI.SkinCenter
{
	public static class SkinCenterColorVisibilityRules
	{
		public static bool HasPrimaryColorPalette(CharacterTemporaryModel character, CharacterTabDescription characterTab)
		{
			return false;
		}

		public static bool HasSecondaryColorPalette(CustomizerViewDescription customizerViewDescription, CharacterTemporaryModel character, CharacterTabDescription characterTab)
		{
			return false;
		}
	}
}
