using Core;
using Game.Battle.Target;
using Game.Global.UI.SkinCenter;
using UnityEngine;

namespace Game.Battle.CustomizationInteraction
{
	public class CustomizationInteractionView : MonoBehaviour, ISerializationCallbackReceiver
	{
		[SerializeField]
		private IdentifiedProperty<CharacterTabDescription> _characterTab;

		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public SkinCenterNavigationTabs NavigationTab { get; private set; }

		public CharacterTabDescription MaleTab { get; private set; }

		public CharacterTabDescription FemaleTab { get; private set; }

		public bool IsCharacterTabSpecified
		{
			get
			{
				return false;
			}
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
