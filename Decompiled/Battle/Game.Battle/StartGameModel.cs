using Game.Global.CharacterCustomization;
using Game.Global.SkinCenter;
using Models.Data;
using Models.References.Location;

namespace Game.Battle;

public class StartGameModel
{
	public SkinCenterModel UserSkinCenterModel { get; }

	public LocationDescription StartGameLocation { get; set; }

	public bool IsActive { get; set; }

	public bool IsBattleLoadingCompleted { get; set; }

	public CharacterCustomizationDialogActivityModel CustomizationDialogActivityModel { get; }

	public StartGameModel(UserClientData userData)
	{
	}
}
