using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.UI.Views;
using Game.Global.SkinCenter.ViewDescriptions.Character;

namespace Game.Global.UI.SkinCenter
{
	public class TouchSkinCenterColorVisibilityUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		[TupleElementNames(new string[] { "primaryColorContainer", "secondaryColorContainer", "tertiaryColorContainer", "toggleColorButton", "primaryColorButton", "secondaryColorButton", "thirdColorButton" })]
		private readonly ValueTuple<SkinCenterContainerView, SkinCenterContainerView, SkinCenterContainerView, SkinCenterSingleTabView, SkinCenterSingleTabView, SkinCenterSingleTabView, SkinCenterSingleTabView> _dialogView;

		private readonly CustomizerViewDescription _customizerViewDescription;

		public TouchSkinCenterColorVisibilityUpdater(SkinCenterDialogModel dialogModel, [TupleElementNames(new string[] { "primaryColorContainer", "secondaryColorContainer", "tertiaryColorContainer", "toggleColorButton", "primaryColorButton", "secondaryColorButton", "thirdColorButton" })] ValueTuple<SkinCenterContainerView, SkinCenterContainerView, SkinCenterContainerView, SkinCenterSingleTabView, SkinCenterSingleTabView, SkinCenterSingleTabView, SkinCenterSingleTabView> dialogView, CustomizerViewDescription customizerViewDescription)
		{
		}

		public void Update()
		{
		}
	}
}
