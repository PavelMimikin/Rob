using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace TalkSystem.TalkSystem.Runtime.Contexts
{
	[Serializable]
	public class PlayerContextNode : RuntimeNode
	{
		[field: SerializeField]
		public LocalizedString Phrase { get; private set; }

		[field: SerializeField]
		public bool IsReturnToPrevious { get; private set; }

		[field: SerializeField]
		public bool IsFinal { get; private set; }

		[field: SerializeField]
		public List<string> TutorialStepsToComplete { get; private set; }

		public PlayerContextNode(LocalizedString phrase, bool isReturnToPrevious, bool isFinal, List<string> tutorialStepsToComplete)
		{
		}
	}
}
