using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Ui.LocationName
{
	public class LocationNameView : MonoBehaviour
	{
		[SerializeField]
		private Animation _animation;

		[SerializeField]
		private AnimationClip _animationClip;

		[SerializeField]
		private TextLabel<string> _name;

		[SerializeField]
		private TextLabel<string> _owner;

		[SerializeField]
		private StateElementBase _ownerState;

		private AnimationState _animationState;

		private bool _wasPlayingOnDisable;

		private float _cachedTime;

		private float _cachedNormalizedTime;

		public bool EnabledRewindOnDisable { get; set; }

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void StartAnimation()
		{
		}

		public void RewindAndStartAnimation()
		{
		}

		public void SetName(string name)
		{
		}

		public void ShowOwner(string ownerName)
		{
		}

		public void HideOwner()
		{
		}
	}
}
