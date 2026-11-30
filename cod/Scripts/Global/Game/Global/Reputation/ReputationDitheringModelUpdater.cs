using Core.Updater;
using Models.References.Character.Customizer;

namespace Game.Global.Reputation
{
	public class ReputationDitheringModelUpdater : IUpdater
	{
		private readonly ReputationSceneModel _skinCenterSceneModel;

		private CharacterSexDescription _lastSex;

		public ReputationDitheringModelUpdater(ReputationDialogModel dialogModel)
		{
		}

		public void Update()
		{
		}
	}
}
