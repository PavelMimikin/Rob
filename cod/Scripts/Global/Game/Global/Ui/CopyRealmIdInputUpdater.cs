using Core.Updater;
using UI;
using UnityEngine.Localization;

namespace Game.Global.UI
{
	public class CopyRealmIdInputUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly MenuRealmInfoView _view;

		private readonly Text<LocalizedString, string, int> _realmId;

		private readonly Text _copiedToSystemBuffer;

		public CopyRealmIdInputUpdater(GlobalModel globalModel, MenuRealmInfoView view, Text copiedToSystemBuffer)
		{
		}

		public void Update()
		{
		}
	}
}
