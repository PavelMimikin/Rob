using Core;
using Models.References;
using UnityEngine;

namespace Game.Global.Tutorial
{
	public class TutorialStepViewDescriptions : ViewDescriptions<TutorialStepDescription, TutorialStepViewDescription>
	{
		[field: SerializeField]
		public Sprite TutorialIcon { get; set; }

		[field: SerializeField]
		public Sprite DebtIcon { get; set; }

		public bool TryGetStepDescription(TutorialStepDescription step, out TutorialStepViewDescription stepDescription)
		{
			stepDescription = null;
			return false;
		}
	}
}
