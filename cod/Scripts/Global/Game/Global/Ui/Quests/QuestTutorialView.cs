using System.Collections.Generic;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using Utils.TweenAnimation;
using Utils.UiState;

namespace Game.Global.UI.Quests
{
	public class QuestTutorialView : MonoBehaviour
	{
		private const int _questWithProgress = 0;

		private const int _intermission = 1;

		private const int _complete = 2;

		[Header("Tutorial")]
		[SerializeField]
		private GameObject _tutorialContainer;

		[SerializeField]
		private LocalizeStringEvent _tutorialText;

		[SerializeField]
		private TweenGroup _tutorialShownTweenGroup;

		[SerializeField]
		private TweenGroup _tutorialUpdateTweenGroup;

		[SerializeField]
		private List<SubStepView> _subStepViews;

		[SerializeField]
		private StateGroup _tutorialStateGroup;

		[SerializeField]
		private Image _icon;

		[SerializeField]
		private StateGameObject _iconStateGroup;

		public void ShowTutorial()
		{
		}

		public void UpdateTutorial()
		{
		}

		public void HideTutorial()
		{
		}

		public void SetIcon(Sprite sprite)
		{
		}

		public void SetIntermissionIcon()
		{
		}

		private void SetIconState(int state)
		{
		}

		public void SetSubStep(int subStep)
		{
		}

		public void HideSubSteps()
		{
		}

		public void SetStepText(LocalizedString tutorialDescription)
		{
		}

		public void SetSubStepsText(global::UI.Text[] subStepDescriptions)
		{
		}
	}
}
