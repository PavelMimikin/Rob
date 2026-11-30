using Content;
using Core;
using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Global.Codex;
using Game.Global.UI;
using Game.Shared.Models;
using Game.UI;
using UnityEngine;

namespace Game.Battle.Buffs
{
	public class WantedBuffUpdater : BaseBuffUpdater
	{
		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly NotificationKeys _notificationKeys;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private int _wantedPoints;

		private bool _isActive;

		public WantedBuffUpdater(Transform buffParent, PersonalNotificationModel personalNotificationModel, LocalizationKeys localizationKeys, IBattleEntitiesModel battleEntitiesModel, CodexBuffsViewDescriptions buffsViewDescriptions, IComponentInstantiateContent<PercentBuffView> buffTemplate, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, INow now, IRegisterDisposable registerDisposable)
			: base(null, null, null, null, null, null)
		{
		}

		public override void Update()
		{
		}
	}
}
