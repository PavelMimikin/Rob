using UI;
using UnityEngine;

namespace Game.ReloadAddressablesDialog
{
	public class ReloadAddressablesDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public ClickButtonView ReloadButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView CancelButton { get; private set; }

		public void SetActive(bool isActive)
		{
		}
	}
}
