using Core;
using Game.Battle.Sounds;
using Game.Battle.Target;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.DialogInteraction
{
	public class DialogInteractionView : MonoBehaviour
	{
		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: SerializeField]
		public LocalizedString Hint { get; private set; }

		[field: SerializeField]
		public LocalizedString Description { get; private set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public Transform MarkerParent { get; private set; }

		[field: SerializeField]
		public EnumViewDescriptionsProperty<BattleCharacterSexSoundEnumViewDescriptions> Sound { get; private set; }
	}
}
