using Core.Pool;
using Core.Updater;
using Game.Global.EpicOnlineServices;
using UnityEngine;

namespace Game.Global.SettingsDialog.Updaters
{
	public class VoiceChatIssuesUpdater : UpdaterPoolItem, IUpdater
	{
		private EosGlobalModel _eosGlobalModel;

		private GameObject _error;

		public VoiceChatIssuesUpdater Init(EosGlobalModel eosGlobalModel, GameObject error)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
