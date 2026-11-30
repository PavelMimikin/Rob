using Core.Updater;
using Game.Global.SkinCenter;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.ViewDescriptions.Character;
using Models.References.GlobalProgression;

namespace Game.Global.Reputation
{
	public class ReputationSceneCameraModelUpdater : IUpdater
	{
		private readonly ReputationViewModel _reputationViewModel;

		private readonly CustomizerViewDescription _customizerViewDescription;

		private readonly ReputationSceneModel _reputationSceneModel;

		private readonly CharacterTemporaryModel _character;

		public ReputationSceneCameraModelUpdater(ReputationDialogModel dialogModel, SkinCenterModel skinCenterModel, ReputationViewModel reputationViewModel, CustomizerViewDescription customizerViewDescription)
		{
		}

		public void Update()
		{
		}

		private ReputationCameraType GetCameraAType(ImprisonmentAwardItemDescription description)
		{
			return ReputationCameraType.Disable;
		}

		private ReputationCameraType GetTattooCameraType(int tattooGrade)
		{
			return ReputationCameraType.Disable;
		}
	}
}
