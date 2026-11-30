using Core;
using Core.Updater;
using Game.Common;
using Game.Global.Achievement;
using Game.Global.Tutorial;
using Game.Global.UI.Quests;
using Game.Realm.Map.Selection;
using Game.Shared.Models;
using Models.References;

namespace Game.Realm.Tutorial
{
	public class RealmTutorialViewUpdater : IUpdater
	{
		private readonly TutorialModel _tutorialModel;

		private readonly RealmModel _realmModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly TutorialStepViewDescriptions _tutorialStepViewDescriptions;

		private readonly QuestTutorialView _questView;

		private readonly RealmSelection.Location _hubSelection;

		private readonly RealmSelection.Location _citySelection;

		private TutorialStepDescription _tutorialStep;

		private readonly AchievementViewDescriptions _achievementViewDescriptions;

		public RealmTutorialViewUpdater(TutorialModel tutorialModel, GlobalUISoundModel uiSoundModel, RealmModel realmModel, GlobalScreenContent globalScreenContent, QuestTutorialView questView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void HideQuest()
		{
		}

		private void UpdateAttentionView(TutorialStepDescription tutorialStep)
		{
		}

		private void SetAttentionView(RealmSelection selection, TutorialStepDescription tutorialStep)
		{
		}

		private void ClearAttentionView()
		{
		}

		private void UpdateTutorialQuestView(TutorialStepDescription tutorialStep)
		{
		}
	}
}
