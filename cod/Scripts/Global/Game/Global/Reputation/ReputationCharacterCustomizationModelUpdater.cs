using Core.Updater;
using Game.Global.SkinCenter.Customization.Models;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.ViewDescriptions.Character;
using Models.References.Character.Customizer;
using Models.References.GlobalProgression;

namespace Game.Global.Reputation
{
	public class ReputationCharacterCustomizationModelUpdater : IUpdater
	{
		private readonly ReputationViewModel _viewModel;

		private readonly ReputationSceneModel _reputationSceneModel;

		private readonly CharacterTemporaryModel _character;

		private readonly CustomizerViewDescription _customizerViewDescription;

		private ImprisonmentAwardItemDescription _awardItemDescription;

		private CharacterSexDescription _characterSex;

		private bool _isNaked;

		public ReputationCharacterCustomizationModelUpdater(ReputationViewModel viewModel, ReputationSceneModel reputationSceneModel, CustomizerViewDescription customizerViewDescription)
		{
		}

		public void Update()
		{
		}

		private void UpdateKeychain(CharacterCustomizationModel customizationModel)
		{
		}

		private void UpdateMask(CharacterCustomizationModel customizationModel)
		{
		}

		private void UpdateBag(CharacterCustomizationModel customizationModel)
		{
		}

		private void UpdateBody(CharacterCustomizationModel customizationModel)
		{
		}

		private void UpdateTattoo(CharacterCustomizationModel customizationModel)
		{
		}

		private bool IsForceBald()
		{
			return false;
		}
	}
}
