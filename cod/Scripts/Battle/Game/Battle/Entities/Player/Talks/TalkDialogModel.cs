using System.Collections.Generic;
using Game.Shared.Models.Screens;
using Models.References;
using TalkSystem;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.Talks
{
	public class TalkDialogModel : ScreenModel
	{
		public readonly HashSet<TutorialStepDescription> TutorialStepsToComplete;

		public TalkGraph Graph { get; private set; }

		public LocalizedString Target { get; private set; }

		public int EntityId { get; private set; }

		public TalkDialogSceneView TalkDialogSceneView { get; private set; }

		public bool IsHidden { get; private set; }

		public void Open(TalkGraph graph, LocalizedString targetName, int entityId, TalkDialogSceneView talkDialogSceneView)
		{
		}

		public void Close()
		{
		}

		public void SetHiddenState(bool isHidden)
		{
		}
	}
}
