using TMPro;
using UI;
using UnityEngine;

namespace Game.Global.UI.Tooltip
{
	public class ArmorStatView : MonoBehaviour
	{
		[field: SerializeField]
		public TextMeshProUGUI AmountLabel { get; private set; }

		[field: SerializeField]
		public SegmentedHealthBarView ArmorBar { get; private set; }
	}
}
