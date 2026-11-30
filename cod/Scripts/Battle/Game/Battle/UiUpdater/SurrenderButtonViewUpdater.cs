using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Ui;
using Game.Shared.Models;
using UnityEngine.Localization;

namespace Game.Battle.UiUpdater
{
	public class SurrenderButtonViewUpdater : IUpdater
	{
		private readonly SurrenderView _uiView;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly INow _now;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly LocalizedString _surrenderLocalizedString;

		private SurrenderState _state;

		public SurrenderButtonViewUpdater(SurrenderView uiView, IBattleEntitiesModel battleEntitiesModel, INow now, PersonalNotificationModel personalNotificationModel, LocalizedString surrenderLocalizedString)
		{
		}

		public void Update()
		{
		}
	}
}
