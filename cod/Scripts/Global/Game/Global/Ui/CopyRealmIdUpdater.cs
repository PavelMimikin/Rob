using Core.Pool;
using Core.Updater;
using UI;
using UnityEngine.Localization;

namespace Game.Global.UI
{
	public class CopyRealmIdUpdater : UpdaterPoolItem, IUpdater
	{
		private GlobalModel _globalModel;

		private TextLabel<LocalizedString, string, int> _realmIdLabel;

		private Text _hiddenInfoLabel;

		public CopyRealmIdUpdater Init(GlobalModel globalModel, TextLabel<LocalizedString, string, int> realmIdLabel, Text hiddenInfoLabel)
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
