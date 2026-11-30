using Core.Updater;
using Framework.Core.Now;

namespace Game.Battle.Entities.Player.Talks.Updaters
{
	internal class TalkPhraseViewUpdater : IUpdater
	{
		private readonly TalkInternalModel _model;

		private readonly TalkDialogView _view;

		private readonly TalkViewDescriptions _talkViewDescriptions;

		private readonly INow _now;

		private readonly int _nameSymbols;

		private int _phraseSymbols;

		private int _maxSymbols;

		private long _startPrintTime;

		private long _finishPrintTime;

		private long _showVariantsTime;

		private bool HasVoiceOver
		{
			get
			{
				return false;
			}
		}

		internal TalkPhraseViewUpdater(TalkInternalModel model, TalkDialogModel dialogModel, BattleScreenContent battleScreenContent, TalkDialogView view, INow now)
		{
		}

		public void Update()
		{
		}

		private void ApplyPhraseTextStyle(bool hasVoiceOver)
		{
		}

		private void PrintFullPhrase(bool delayVariants)
		{
		}

		private void ShowVariants()
		{
		}

		private void ApplyVisibleSymbols(int totalVisible)
		{
		}
	}
}
