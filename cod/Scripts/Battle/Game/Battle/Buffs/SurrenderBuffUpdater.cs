using Content;
using Core;
using Framework.Core.Now;
using Game.Global.Codex;
using Game.Global.UI;
using Game.UI;
using UnityEngine;

namespace Game.Battle.Buffs
{
	public class SurrenderBuffUpdater : BaseBuffUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly INow _now;

		private bool _isActive;

		public SurrenderBuffUpdater(Transform buffParent, IBattleEntitiesModel battleEntitiesModel, CodexBuffsViewDescriptions buffsViewDescriptions, IComponentInstantiateContent<PercentBuffView> buffTemplate, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, INow now, IRegisterDisposable registerDisposable)
			: base(null, null, null, null, null, null)
		{
		}

		public override void Update()
		{
		}
	}
}
