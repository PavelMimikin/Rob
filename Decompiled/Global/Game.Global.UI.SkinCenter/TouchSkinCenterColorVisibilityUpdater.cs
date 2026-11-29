using Core.Updater;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.UI.Views;
using Game.Global.SkinCenter.ViewDescriptions.Character;

namespace Game.Global.UI.SkinCenter;

public class TouchSkinCenterColorVisibilityUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel;

	private readonly SkinCenterSceneModel _skinCenterSceneModel;

	private readonly (SkinCenterContainerView primaryColorContainer, SkinCenterContainerView secondaryColorContainer, SkinCenterContainerView tertiaryColorContainer, SkinCenterSingleTabView toggleColorButton, SkinCenterSingleTabView primaryColorButton, SkinCenterSingleTabView secondaryColorButton, SkinCenterSingleTabView thirdColorButton) _dialogView;

	private readonly CustomizerViewDescription _customizerViewDescription;

	public TouchSkinCenterColorVisibilityUpdater(SkinCenterDialogModel dialogModel, (SkinCenterContainerView primaryColorContainer, SkinCenterContainerView secondaryColorContainer, SkinCenterContainerView tertiaryColorContainer, SkinCenterSingleTabView toggleColorButton, SkinCenterSingleTabView primaryColorButton, SkinCenterSingleTabView secondaryColorButton, SkinCenterSingleTabView thirdColorButton) dialogView, CustomizerViewDescription customizerViewDescription)
	{
	}

	public void Update()
	{
	}
}
