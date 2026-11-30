using UI;
using UnityEngine;

namespace Game.Global.SettingsDialog.Views
{
	public class PerformanceInfoSettingsView : MonoBehaviour
	{
		[field: SerializeField]
		public StepperView StepperView { get; private set; }

		[field: SerializeField]
		public ToggleStateView FpsToggle { get; private set; }

		[field: SerializeField]
		public ToggleStateView PingToggle { get; private set; }

		[field: SerializeField]
		public ToggleStateView PacketLossToggle { get; private set; }
	}
}
