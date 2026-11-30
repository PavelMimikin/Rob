using Game.Global.Reputation;
using Game.Global.UI.SkinCenter;
using Game.Shared.Models.Screens;
using Models.Models.ClanBattle;

namespace Game.Global.Sounds
{
	public class BattleSoundStateModelUpdater : SoundStateModelUpdater
	{
		private readonly ClanBattleModel _clanBattleModel;

		private readonly IScreenModel _rouletteDialogModel;

		public BattleSoundStateModelUpdater(SpaceSoundModel spaceSoundModel, SkinCenterDialogModel skinCenterModel, ReputationDialogModel reputationModel, IScreenModel sideMenuModel, ClanBattleModel clanBattleModel, IScreenModel rouletteDialogModel, SpaceSoundStates defaultState)
			: base(null, null, null, null, SpaceSoundStates.None)
		{
		}

		protected override SpaceSoundStates GetDefaultState()
		{
			return SpaceSoundStates.None;
		}
	}
}
