using Core;
using Core.Updater;
using Game.Global;
using Game.Global.SkinCenter.Customization.Views;
using Game.Global.SkinCenter.ViewDescriptions.Character;
using Models.Models.CustomizationModel;
using Models.Models.CustomizationVersionModel;

namespace Game.Battle.EntityModel.BattleCharacter.Customize
{
	public class CharacterCustomizationViewUpdater : IUpdater
	{
		private readonly IUpdater _modelUpdater;

		private readonly IUpdater _viewUpdater;

		private readonly IUpdater _constrictViewUpdater;

		public CharacterCustomizationViewUpdater(CharacterClientModel characterClientModel, CharacterCustomizationView customizationView, CustomizerViewDescription customizerViewDescription, ICustomizationModel customizationModel, ICustomizationVersionModel versionModel, ScopesLoadingModel scopesLoadingModel, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}
