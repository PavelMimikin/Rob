using Core.Updater;
using Game.Global.EpicOnlineServices;
using UnityEngine;

namespace Game.Battle.VoiceChat
{
	public class VoiceChatBattleIssuesViewUpdater : IUpdater
	{
		private readonly EosGlobalModel _eosGlobalModel;

		private readonly GameObject _issuesView;

		private bool? _hasIssues;

		public VoiceChatBattleIssuesViewUpdater(EosGlobalModel eosGlobalModel, GameObject issuesView)
		{
		}

		public void Update()
		{
		}
	}
}
