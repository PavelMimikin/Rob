using System;
using Game.Shared.Models;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global
{
	[Serializable]
	public class LoadingStepViewDescription
	{
		[field: SerializeField]
		public LoadingState Step { get; private set; }

		[field: SerializeField]
		public int Progress { get; private set; }

		[field: SerializeField]
		public float ExpectedDuration { get; private set; }

		[field: SerializeField]
		public LocalizedString Description { get; private set; }
	}
}
