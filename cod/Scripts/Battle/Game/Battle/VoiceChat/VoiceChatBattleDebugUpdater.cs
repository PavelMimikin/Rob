using Core;
using Core.Updater;
using Game.Global.EpicOnlineServices;
using Game.Global.UI;

namespace Game.Battle.VoiceChat
{
	public class VoiceChatBattleDebugUpdater : IUpdater
	{
		private readonly IUpdater[] _updaters;

		public VoiceChatBattleDebugUpdater(EosGlobalModel eosGlobalModel, BattleModel battleModel, BattleScreenView view, VoiceChatBattleDebugView voiceChatBattleDebugView, UiContainersView uiContainersView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
