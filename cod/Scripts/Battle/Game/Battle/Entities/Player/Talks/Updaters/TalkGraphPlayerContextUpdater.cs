using Core.Updater;
using Game.Battle.Use;
using Game.Global.Localization;
using TalkSystem.TalkSystem.Runtime.Contexts;
using TalkSystem.TalkSystem.Runtime.Primitives;

namespace Game.Battle.Entities.Player.Talks.Updaters
{
	internal class TalkGraphPlayerContextUpdater : IUpdater
	{
		private readonly TalkInternalModel _model;

		private readonly TalkDialogView _view;

		private readonly TalkLocalizationKeys _localizationKeys;

		private readonly UseHintViewDescription _useHintViewDescription;

		public TalkGraphPlayerContextUpdater(TalkInternalModel model, BattleScreenContent battleScreenContent, TalkDialogView view)
		{
		}

		public void Update()
		{
		}

		private IconHintEnum GetIconHint(PlayerContextNode playerContextNode)
		{
			return IconHintEnum.None;
		}
	}
}
