using Core.Updater;
using Game.Battle.VoiceChat;
using Game.Global.Chat;
using Game.Global.EpicOnlineServices;
using Game.Global.Settings;
using Utils.UiState;

namespace Game.Battle.Ui
{
	public class PlayerVoiceChatStatusViewUpdater : IUpdater
	{
		private readonly GameSettingsModel _gameSettingsModel;

		private readonly EosGlobalModel _eosGlobalModel;

		private readonly VoiceChatBattleRoomModel _voiceChatBattleRoomModel;

		private readonly ChatRestrictionModel _chatRestrictionModel;

		private readonly EnumStateElement<VoiceChatStatus> _view;

		public PlayerVoiceChatStatusViewUpdater(GameSettingsModel gameSettingsModel, EosGlobalModel eosGlobalModel, VoiceChatBattleRoomModel voiceChatBattleRoomModel, ChatRestrictionModel chatRestrictionModel, EnumStateElement<VoiceChatStatus> view)
		{
		}

		public void Update()
		{
		}
	}
}
