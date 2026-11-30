using System.Collections.Generic;
using Content.ContentWrappers;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Global;

namespace Game.Battle.KillLogs
{
	public class KillLogsViewUpdater : IUpdater
	{
		private readonly BattleModel _battleModel;

		private readonly KillLogsView _killLogsView;

		private readonly PooledLoadedComponentContent<KillLogLineView> _killLogContent;

		private readonly HashSet<IDisposableContent<KillLogLineView>> _activeContent;

		private readonly HashSet<IDisposableContent<KillLogLineView>> _contentToRemove;

		private float _currentDelay;

		public KillLogsViewUpdater(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, KillLogsView uiViewKillLogsView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void RemoveLogs()
		{
		}

		private void RemoveLog(IDisposableContent<KillLogLineView> logContent)
		{
		}

		private void UpdateLogs()
		{
		}

		private void CreateLog(KillLogsModel.KillLog killLog)
		{
		}
	}
}
