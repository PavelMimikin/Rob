using Content;
using Core;
using Framework.Core.Now;
using Game.Global.Codex;
using Game.Global.UI;
using Game.UI;
using UnityEngine;

namespace Game.Battle.Buffs
{
	public class LocationBuffUpdater : BaseBuffUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CodexBuffsViewDescriptions _buffsViewDescriptions;

		private bool _isActive;

		private CodexBuffsDescription _registeredCodexBuffDescription;

		public LocationBuffUpdater(Transform buffParent, IBattleEntitiesModel battleEntitiesModel, CodexBuffsViewDescriptions buffsViewDescriptions, IComponentInstantiateContent<PercentBuffView> buffTemplate, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, INow now, IRegisterDisposable registerDisposable)
			: base(null, null, null, null, null, null)
		{
		}

		public override void Update()
		{
		}
	}
}
