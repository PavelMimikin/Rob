using System;
using Analytics.GameStart;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global
{
	[Serializable]
	public class StartLoadingStepViewDescription
	{
		[field: SerializeField]
		public GameStartStep Step { get; private set; }

		[field: SerializeField]
		public int Progress { get; private set; }

		[field: SerializeField]
		public float ExpectedDuration { get; private set; }

		[field: SerializeField]
		public LocalizedString Description { get; private set; }
	}
}
