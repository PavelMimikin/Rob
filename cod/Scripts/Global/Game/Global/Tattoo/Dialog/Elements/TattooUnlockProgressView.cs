using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Global.Tattoo.Dialog.Elements
{
	public class TattooUnlockProgressView : MonoBehaviour
	{
		[SerializeField]
		private Image _circleImage;

		[SerializeField]
		private TextLabel<int, int> _progressText;

		public void SetProgress(int current, int max)
		{
		}
	}
}
