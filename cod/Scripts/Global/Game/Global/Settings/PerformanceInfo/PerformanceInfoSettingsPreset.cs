using UnityEngine;

namespace Game.Global.Settings.PerformanceInfo
{
	[CreateAssetMenu(fileName = "PerformanceInfoSettingsPreset", menuName = "ScriptableObjects/Settings/PerformanceInfoSettingsPreset")]
	public class PerformanceInfoSettingsPreset : ScriptableObject
	{
		[field: SerializeField]
		public PerformanceInfoSettings PerformanceInfoSettings { get; private set; }

		[field: SerializeField]
		public bool ShowFps { get; private set; }

		[field: SerializeField]
		public bool ShowPing { get; private set; }

		[field: SerializeField]
		public bool ShowPacketLoss { get; private set; }

		[field: SerializeField]
		public bool ShowNetStats { get; private set; }

		[field: SerializeField]
		public bool ShowNetGraph { get; private set; }
	}
}
