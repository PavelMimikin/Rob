using Content;
using Core;
using Framework.Core.Now;
using Game.Global.Codex;
using Game.Global.Codex.Models;
using Game.Global.UI;
using Game.UI;
using UnityEngine;

namespace Game.Battle.Buffs
{
	public class CopReinforcementBuffUpdater : BaseBuffUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ClientCodexModel _codex;

		private readonly INow _now;

		private bool _isActive;

		public CopReinforcementBuffUpdater(Transform buffParent, IBattleEntitiesModel battleEntitiesModel, CodexBuffsViewDescriptions buffsViewDescriptions, IComponentInstantiateContent<PercentBuffView> buffTemplate, ClientCodexModel codex, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, INow now, IRegisterDisposable registerDisposable)
			: base(null, null, null, null, null, null)
		{
		}

		public override void Update()
		{
		}
	}
}
