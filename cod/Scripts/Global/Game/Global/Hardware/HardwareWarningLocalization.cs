using System;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Hardware
{
	[Serializable]
	public class HardwareWarningLocalization
	{
		[field: SerializeField]
		public Text NoAvx2 { get; private set; }

		[field: SerializeField]
		public Text OutdatedIntelMicrocode { get; private set; }

		[field: SerializeField]
		public Text NoGraphicsDriver { get; private set; }

		[field: SerializeField]
		public Text WeakGraphics { get; private set; }

		[field: SerializeField]
		public Text LowSystemMemory { get; private set; }

		[field: SerializeField]
		public Text LowProcessorCount { get; private set; }

		[field: SerializeField]
		public Text OutdatedOperatingSystem { get; private set; }

		[field: SerializeField]
		public Text NoComputeShaders { get; private set; }

		public LocalizedString GetDescription(HardwareIssue issue)
		{
			return null;
		}
	}
}
