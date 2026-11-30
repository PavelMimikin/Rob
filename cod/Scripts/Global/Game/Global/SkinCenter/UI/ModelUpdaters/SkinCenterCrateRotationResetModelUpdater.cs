using Core.Updater;
using Game.Global.BattlePass;
using Game.Global.CustomizeScene;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;

namespace Game.Global.SkinCenter.UI.ModelUpdaters
{
	public class SkinCenterCrateRotationResetModelUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterShopPackPreviewModel _previewModel;

		private readonly CustomizeSceneRotationModel _rotationModel;

		private BattlePassRewardId? _selectedReward;

		public SkinCenterCrateRotationResetModelUpdater(SkinCenterDialogModel dialogModel, CustomizeSceneRotationModel rotationModel)
		{
		}

		public void Update()
		{
		}

		private BattlePassRewardId? GetCrateReward()
		{
			return null;
		}
	}
}
