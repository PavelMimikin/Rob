using Content;
using Core;
using Framework.Core.Now;
using Game.Global;
using Game.Global.Codex;
using Game.Global.UI;
using Game.Shared.Models;
using Game.UI;
using Models.Models.BattleCharacter;
using Models.References.RobberAuthority;
using UnityEngine;

namespace Game.Battle.Buffs
{
	public class RobberBuffUpdater : BaseBuffUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BuffViewDescriptions _buffViewDescriptions;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly BattleUISoundModel _soundModel;

		private RobberAuthorityLevelDescription _level;

		private int _authorityPoints;

		private bool _isActive;

		public RobberBuffUpdater(Transform buffParent, PersonalNotificationModel personalNotificationModel, BattleUISoundModel soundModel, IBattleEntitiesModel battleEntitiesModel, BuffViewDescriptions buffViewDescriptions, CodexBuffsViewDescriptions buffsViewDescriptions, IComponentInstantiateContent<PercentBuffView> buffTemplate, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, INow now, IRegisterDisposable registerDisposable)
			: base(null, null, null, null, null, null)
		{
		}

		public override void Update()
		{
		}

		private void UpdateView(BattleCharacterModel character)
		{
		}

		private int GetLevelIndex(RobberAuthorityLevelDescription levelDescription)
		{
			return 0;
		}

		private void AwardLevelUpBonuses(RobberAuthorityLevelDescription oldLevel, RobberAuthorityLevelDescription newLevel)
		{
		}
	}
}
