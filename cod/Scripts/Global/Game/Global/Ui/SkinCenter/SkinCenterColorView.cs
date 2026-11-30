using UI;
using UnityEngine;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterColorView : MonoBehaviour
	{
		private bool? _selected;

		private bool? _confirmed;

		[field: SerializeField]
		public ImageView Image { get; private set; }

		[field: SerializeField]
		public ClickButtonView Button { get; private set; }

		[field: SerializeField]
		private GameObject Selected { get; set; }

		[field: SerializeField]
		private GameObject Confirmed { get; set; }

		public void SetSelected(bool value)
		{
		}

		public void SetConfirmed(bool value)
		{
		}
	}
}
