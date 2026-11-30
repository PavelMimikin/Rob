using Core.Updater;
using Game.Global.Codex;
using Game.Global.Party;
using Game.Global.UI;

namespace Game.Realm.Map.InfoPanel
{
	public class InfoPanelPartyBonusUpdater : IUpdater
	{
		private readonly RealmInfoPanelDialogView _view;

		private readonly RealmModel _realmModel;

		private readonly PartyModel _partyModel;

		private readonly CodexBuffsViewDescriptions _buffsViewDescriptions;

		private int? _partySize;

		public InfoPanelPartyBonusUpdater(RealmInfoPanelDialogView view, RealmModel realmModel, PartyModel partyModel, CodexBuffsViewDescriptions buffsViewDescriptions)
		{
		}

		public void Update()
		{
		}

		private void SetBuff(PercentBuffView view, CodexBuffsDescription description, float value, PercentBuffView.ModifierState state)
		{
		}
	}
}
