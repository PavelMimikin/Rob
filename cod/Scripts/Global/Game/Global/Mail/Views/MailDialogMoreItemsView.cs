using UI;
using UnityEngine;

namespace Game.Global.Mail.Views
{
	public class MailDialogMoreItemsView : MonoBehaviour
	{
		[field: SerializeField]
		public TextLabel<int> Count { get; private set; }
	}
}
