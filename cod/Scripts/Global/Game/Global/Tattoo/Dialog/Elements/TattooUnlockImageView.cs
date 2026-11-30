using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Global.Tattoo.Dialog.Elements
{
	public class TattooUnlockImageView : MonoBehaviour
	{
		[SerializeField]
		private Image _icon;

		[SerializeField]
		private TextLabel<int, int> _text;

		public void SetIcon(Sprite sprite)
		{
		}

		public void SetGrade(int current, int max)
		{
		}
	}
}
