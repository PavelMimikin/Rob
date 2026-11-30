using Core.Updater;
using Game.Battle.VoiceChat;
using Game.Global;
using Game.Global.Chat;
using Game.Global.EpicOnlineServices;
using Game.Global.Settings;

namespace Game.Battle.Ui
{
	public class TouchVoiceChatButtonViewUpdater : IUpdater
	{
		private readonly GameSettingsModel _gameSettings;

		private readonly EosGlobalModel _eosGlobalModel;

		private readonly ChatRestrictionModel _chatRestrictionModel;

		private readonly VoiceChatBattleRoomModel _voiceChatBattleRoom;

		private readonly TouchVoiceChatButtonView _buttonView;

		public TouchVoiceChatButtonViewUpdater(GlobalModel globalModel, BattleModel battleModel, TouchUiView view)
		{
		}

		public void Update()
		{
		}
	}
}
