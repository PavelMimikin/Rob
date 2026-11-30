using UnityEngine;

namespace Game.Global.UI.BlackScreen
{
	public class BlackScreenView : MonoBehaviour
	{
		[field: SerializeField]
		public Animation BlackScreenAnimation { get; private set; }

		[field: SerializeField]
		public AnimationClip EntryBlackscreen { get; private set; }

		[field: SerializeField]
		public AnimationClip ExitBlackscreen { get; private set; }

		public bool IsAnimationPlaying
		{
			get
			{
				return false;
			}
		}

		public void ResetBlackScreenAnimation()
		{
		}

		public void PlayBlackScreenEntryAnimation()
		{
		}

		public void PlayBlackScreenExitAnimation()
		{
		}
	}
}
