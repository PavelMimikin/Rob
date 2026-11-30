using UnityEngine;
using UnityEngine.Localization.Components;

namespace Game.Global.Mail.Views
{
	public class MailDialogErrorLabelView : MonoBehaviour
	{
		[field: SerializeField]
		public LocalizeStringEvent ErrorLabel { get; private set; }
	}
}
