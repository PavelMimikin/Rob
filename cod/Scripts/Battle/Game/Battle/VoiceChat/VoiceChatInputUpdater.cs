using Core.Updater;
using Game.Battle.Inputs;
using Game.Global;
using Game.Global.Settings;
using Game.Global.Settings.VoiceChat;

namespace Game.Battle.VoiceChat
{
	public class VoiceChatInputUpdater : IUpdater
	{
		private readonly GameSettingsModel _gameSettings;

		private readonly InputModel _voiceChatInputModel;

		private readonly VoiceChatBattleRoomModel _voiceChatBattleRoomModel;

		private VoiceChatMode? _voiceChatMode;

		public VoiceChatInputUpdater(GlobalModel globalModel, BattleModel battleModel)
		{
		}

		public void Update()
		{
		}
	}
}
