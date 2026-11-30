using Core;
using Core.Updater;

namespace Game.Battle.VoiceChat
{
	public class VoiceChatBattleDebugGizmosUpdater : IUpdater
	{
		private readonly VoiceChatBattleRoomModel _voiceChatBattleRoomModel;

		public VoiceChatBattleDebugGizmosUpdater(BattleModel battleModel, BattleScreenView battleScreenView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void OnDrawGizmos()
		{
		}
	}
}
