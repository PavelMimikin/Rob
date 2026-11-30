using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.ProcessingDialog
{
	public class ProcessingDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public TextLabel<LocalizedString> Description { get; private set; }
	}
}
