using System;
using UI;
using UnityEngine;

namespace Game.Global.Localization
{
	[Serializable]
	public class AntiCheatLocalization
	{
		[field: SerializeField]
		public Text InterfaceNotFound { get; private set; }

		[field: SerializeField]
		public Text<int>.ReadOnly ModuleNotLoaded { get; private set; }

		[field: SerializeField]
		public Text<string>.ReadOnly Violation { get; private set; }

		[field: SerializeField]
		public Text SecurityViolationReason { get; private set; }
	}
}
