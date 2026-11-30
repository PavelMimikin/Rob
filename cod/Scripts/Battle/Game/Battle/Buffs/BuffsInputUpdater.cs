using Core.Updater;
using Game.Global;
using Game.Global.Codex;
using Game.UI;

namespace Game.Battle.Buffs
{
	public class BuffsInputUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly IUpdater _updater;

		public BuffsInputUpdater(GlobalModel globalModel, ClickableItemsModel<CodexBuffsDescription> codexClickableItemsModel)
		{
		}

		public void Update()
		{
		}

		private void OnClicked(CodexBuffsDescription description)
		{
		}
	}
}
