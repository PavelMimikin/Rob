using AK.Wwise;
using Game.Battle.Entities.BattleCharacter;
using UnityEngine;

namespace Game.Battle.Interaction.Custom
{
	public class StripDancerInteractionView : CustomInteractionView
	{
		private readonly int _trigger;

		[field: SerializeField]
		public Animator Animator { get; private set; }

		[field: SerializeField]
		public AnimationStateAssistant Assistant { get; private set; }

		[field: SerializeField]
		public Event Sound { get; private set; }

		public override bool IsBusy
		{
			get
			{
				return false;
			}
		}

		public override bool HideOnCooldown
		{
			get
			{
				return false;
			}
		}

		public override void CustomAction()
		{
		}
	}
}
