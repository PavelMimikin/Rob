using Game.Common;
using Game.Global.ImprisonmentYears;
using Game.Global.SkinCenter;
using Models.Models.BattleCharacter;
using Network.Connection;

namespace Game.Global.Reputation
{
	public class TouchReputationDialogInputHandler : ReputationDialogInputHandler
	{
		public TouchReputationDialogInputHandler(GlobalModel globalModel, ReputationViewModel reputationViewModel, ReputationDialogModel dialogModel, ReputationSceneModel reputationSceneModel, TouchReputationDialogView view, SkinCenterModel skinCenterModel, IImprisonmentYearsReadonlyModel claimedImprisonmentYearsModel, GlobalScreenContent globalScreenContent, IRoomConnection roomConnection, InputActions inputActions, BattleCharacterModel playerServerModel, IImprisonmentYearsReadonlyModel imprisonmentYearsModel)
			: base(null, null, null, null, null, null, null, null, null, null, null, null)
		{
		}
	}
}
