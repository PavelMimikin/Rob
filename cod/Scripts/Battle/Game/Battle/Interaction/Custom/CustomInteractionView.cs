using AK.Wwise;
using Game.Battle.Target;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Interaction.Custom
{
	public abstract class CustomInteractionView : MonoBehaviour
	{
		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: SerializeField]
		public LocalizedString Hint { get; private set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public TargetActionPriority Priority { get; private set; }

		[field: SerializeField]
		[field: Min(0f)]
		[field: Tooltip("Seconds")]
		public float Cooldown { get; private set; }

		[field: SerializeField]
		[field: Tooltip("Optional. Varies by player's Gender switch")]
		public Event InteractSound { get; private set; }

		[field: SerializeField]
		public CustomInteractionSoundSource InteractSoundSource { get; private set; }

		public virtual bool IsBusy
		{
			get
			{
				return false;
			}
		}

		public virtual bool HideOnCooldown
		{
			get
			{
				return false;
			}
		}

		public abstract void CustomAction();
	}
}
