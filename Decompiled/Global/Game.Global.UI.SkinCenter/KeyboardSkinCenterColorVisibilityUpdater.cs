using Core.Updater;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.UI.Views;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.SkinCenter.ViewDescriptions.Character;
using UnityEngine.Localization.Components;

namespace Game.Global.UI.SkinCenter;

public class KeyboardSkinCenterColorVisibilityUpdater : IUpdater
{
	private readonly SkinCenterSceneModel _skinCenterSceneModel;

	private readonly SkinCenterDialogModel _dialogModel;

	private readonly (SkinCenterContainerView colorContainer, SkinCenterContainerView primaryColorContainer, SkinCenterContainerView secondaryColorContainer, SkinCenterContainerView tertiaryColorContainer, LocalizeStringEvent primaryColorTitle, LocalizeStringEvent secondaryColorTitle, LocalizeStringEvent tertiaryColorTitle) _dialogView;

	private readonly CharacterColorTabViewDescriptions _characterColorTabViewDescriptions;

	private readonly CustomizerViewDescription _customizerViewDescription;

	public KeyboardSkinCenterColorVisibilityUpdater(SkinCenterDialogModel dialogModel, (SkinCenterContainerView colorContainer, SkinCenterContainerView primaryColorContainer, SkinCenterContainerView secondaryColorContainer, SkinCenterContainerView tertiaryColorContainer, LocalizeStringEvent primaryColorTitle, LocalizeStringEvent secondaryColorTitle, LocalizeStringEvent tertiaryColorTitle) dialogView, CharacterColorTabViewDescriptions characterColorTabViewDescriptions, CustomizerViewDescription customizerViewDescription)
	{
	}

	public void Update()
	{
	}

	private bool NeedShowPrimaryColor(CharacterTabDescription characterTab)
	{
		return false;
	}

	private bool NeedShowSecondaryColor(CharacterTabDescription characterTab)
	{
		return false;
	}
}
