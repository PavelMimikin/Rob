using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Global.RegionSwitch
{
	public class RegionEntryView : MonoBehaviour
	{
		[field: SerializeField]
		public LocalizeStringEvent RegionNameLabel { get; private set; }

		[field: SerializeField]
		public TextMeshProUGUI PingLabel { get; private set; }

		[field: SerializeField]
		[field: EnumInfo(typeof(RegionEntrySelection))]
		public EnumStateElement<RegionEntrySelection> SelectionState { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Button { get; private set; }
	}
}
