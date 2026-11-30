using Content;
using Core;
using Core.Updater;
using Game.Battle.Ui;
using Game.Common;
using Game.Global;
using Game.Global.Codex;
using Game.Global.UI;
using Game.UI;

namespace Game.Battle.Buffs
{
	public class BuffsUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public BuffsUpdater(GlobalModel globalModel, BattleModel battleModel, IBattleUiView uiView, GlobalScreenContent globalScreenContent, IComponentInstantiateContent<PercentBuffView> buffTemplate, BattleScreenContent battleScreenContent, ClickableItemsModel<CodexBuffsDescription> buffsClickableItemsModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
