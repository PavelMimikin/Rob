using Game.Global.SkinCenter;
using Models.Data;
using Models.Models.CustomizationVersionModel;

namespace Game.MainMenu;

public class MainMenuGlobalModel
{
	private readonly RegionUserClientData _regionUserData;

	public bool IsInRegion => false;

	public ICustomizationVersionModel UserCustomizationVersionModel { get; }

	public SkinCenterModel UserSkinCenterModel { get; }

	public MainMenuGlobalModel(UserClientData userData, RegionUserClientData regionUserData)
	{
	}
}
