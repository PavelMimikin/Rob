using Game.Global.SkinCenter.Customization.Models;
using Game.Global.SkinCenter.UI.Models;
using Game.MainMenu.EditNickname;
using Game.MainMenu.FutureUpdates;

namespace Game.MainMenu;

public class MainMenuModel
{
	public PlayerInfoModel PlayerInfoModel;

	public MainMenuDialogModel MainMenuDialogModel { get; }

	public SkinLoadingModel<CustomizationMaleSnapshotModel> MaleLoadingModel { get; }

	public SkinLoadingModel<CustomizationFemaleSnapshotModel> FemaleLoadingModel { get; }

	public bool IsCharacterVisible { get; set; }

	public FutureUpdatesDialogModel FutureUpdatesDialogModel { get; }

	public SkinCenterShopPacksModel ShopPacksModel { get; }
}
