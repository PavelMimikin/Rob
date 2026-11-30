using Core;
using Core.Updater;
using Game.Common;
using Game.Global.Achievement;
using Game.Global.Tutorial;
using Game.Global.UI.Quests;
using Game.Shared.Models;
using Models.Models.RegionUserBattleRoom;
using Models.References;

namespace Game.Battle.Tutorial
{
	public class BattleTutorialQuestViewUpdater : IUpdater
	{
		private readonly TutorialModel _tutorialModel;

		private readonly RegionUserBattleRoomModel _battleRoomModel;

		private readonly BattleModel _battleModel;

		private readonly TutorialStepViewDescriptions _tutorialStepViewDescriptions;

		private readonly AchievementViewDescriptions _achievementViewDescriptions;

		private readonly QuestTutorialView _questView;

		private readonly GlobalUISoundModel _uiSoundModel;

		private TutorialStepDescription _tutorialStep;

		private bool _isVisible;

		private int? _tutorialSubStep;

		private bool _isDebtActive;

		public BattleTutorialQuestViewUpdater(TutorialModel tutorialModel, RegionUserBattleRoomModel battleRoomModel, BattleModel battleModel, QuestTutorialView questView, GlobalScreenContent globalScreenContent, GlobalUISoundModel uiSoundModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateQuestView(TutorialStepDescription tutorialStep)
		{
		}

		private void HideQuest()
		{
		}

		private bool IsVisible()
		{
			return false;
		}

		private bool IsDebtActive()
		{
			return false;
		}
	}
}
