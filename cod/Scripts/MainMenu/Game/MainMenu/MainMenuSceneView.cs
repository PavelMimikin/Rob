using Game.Global.SkinCenter.Customization.Views;
using Game.Global.SkinCenter.Scene;
using UnityEngine;
using Utils.UiState;

namespace Game.MainMenu
{
	public class MainMenuSceneView : MonoBehaviour
	{
		[field: SerializeField]
		public GameObject ObjectEventView { get; private set; }

		[field: SerializeField]
		public Camera Camera { get; private set; }

		[field: SerializeField]
		public GameObject CharecterPlaceholder { get; private set; }

		[field: SerializeField]
		public CharacterCustomizationView Man { get; private set; }

		[field: SerializeField]
		public CharacterCustomizationView Woman { get; private set; }

		[field: SerializeField]
		public StateElementBase StateCustomization { get; private set; }

		[field: SerializeField]
		public Animator ManAnimator { get; private set; }

		[field: SerializeField]
		public Animator WomenAnimator { get; private set; }

		[field: SerializeField]
		public SkinCenterSceneView SkinCenterView { get; private set; }

		private void Awake()
		{
		}

		public void SetShow(bool needShow)
		{
		}
	}
}
