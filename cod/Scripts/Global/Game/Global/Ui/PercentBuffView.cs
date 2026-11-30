using Content.ContentWrappers;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Utils.TweenAnimation;
using Utils.UiState;

namespace Game.Global.UI
{
	public class PercentBuffView : MonoBehaviour, IComponentContent
	{
		public enum ProgressState
		{
			Negative = 0,
			Normal = 1,
			Positive = 2
		}

		public enum BackgroundState
		{
			Negative = 0,
			Normal = 1
		}

		public enum ModifierState
		{
			Percent = 0,
			Level = 1,
			Solo = 2,
			Duo = 3
		}

		[SerializeField]
		private Image _icon;

		[SerializeField]
		private EnumStateElement<BackgroundState> _iconState;

		[SerializeField]
		private EnumStateElement<BackgroundState> _backgroundState;

		[SerializeField]
		private GameObject _modifierHolder;

		[SerializeField]
		private StateElementBase _modifierState;

		[SerializeField]
		private TextLabel<float> _modifier;

		[SerializeField]
		private GameObject _stackHolder;

		[SerializeField]
		private TextLabel<int> _stack;

		[SerializeField]
		private GameObject _progressHolder;

		[SerializeField]
		private EnumStateElement<ProgressState> _progressState;

		[SerializeField]
		private Image _progress;

		[SerializeField]
		private ColorTweenAnimation _animNegative;

		[SerializeField]
		private ColorTweenAnimation _animNormal;

		[field: SerializeField]
		public TweenAnimation LevelUpAnimation { get; private set; }

		[field: SerializeField]
		public TweenAnimation AppearanceAnimation { get; private set; }

		[field: SerializeField]
		public TweenAnimation Animation { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Button { get; private set; }

		public void SetIcon(Sprite sprite)
		{
		}

		public void SetBackground(BackgroundState backgroundState)
		{
		}

		public void SetActiveModifier(bool isVisible)
		{
		}

		public void SetModifier(float amount, ModifierState modifierState)
		{
		}

		public void SetActiveStack(bool isVisible)
		{
		}

		public void SetStack(int value)
		{
		}

		public void PlayAnimatingStack(ProgressState state)
		{
		}

		public void SetProgressSettings(bool isVisible, ProgressState progressState)
		{
		}

		public void SetProgress(float progress)
		{
		}

		public void Reset()
		{
		}

		public void ResetOnDisposeContent()
		{
		}
	}
}
