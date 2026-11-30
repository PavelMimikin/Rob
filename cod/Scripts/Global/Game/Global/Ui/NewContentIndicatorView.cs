using TMPro;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.UI
{
	public class NewContentIndicatorView : MonoBehaviour
	{
		private static readonly int _play;

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private StateGroup _countStateGroup;

		[SerializeField]
		private TMP_Text _countText;

		public void Show()
		{
		}

		public void PlayAnimation()
		{
		}

		public void Hide()
		{
		}

		public void SetCount(int count)
		{
		}
	}
}
