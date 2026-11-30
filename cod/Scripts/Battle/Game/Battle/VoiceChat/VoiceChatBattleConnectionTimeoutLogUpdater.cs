using System;
using Core.Updater;
using Game.Global;

namespace Game.Battle.VoiceChat
{
	public class VoiceChatBattleConnectionTimeoutLogUpdater : IUpdater
	{
		private static readonly TimeSpan _connectionTimeout;

		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private bool _isLogged;

		private bool _isWaitingConnection;

		private float _startTime;

		public VoiceChatBattleConnectionTimeoutLogUpdater(GlobalModel globalModel, BattleModel battleModel)
		{
		}

		public void Update()
		{
		}
	}
}
