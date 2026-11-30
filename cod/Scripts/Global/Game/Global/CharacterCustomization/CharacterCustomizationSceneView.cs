using AK.Wwise;
using Game.Global.SkinCenter.Scene;
using UnityEngine;
using UnityEngine.Playables;

namespace Game.Global.CharacterCustomization
{
	public class CharacterCustomizationSceneView : MonoBehaviour
	{
		[field: SerializeField]
		public GameObject ObjectEventView { get; private set; }

		[field: SerializeField]
		public Camera Camera { get; private set; }

		[Header("Intro")]
		[field: SerializeField]
		public Animator ManAnimator { get; private set; }

		[field: SerializeField]
		public Animator WomenAnimator { get; private set; }

		[field: SerializeField]
		public SkinCenterSceneView SkinCenterView { get; private set; }

		[field: SerializeField]
		public PlayableDirector PlayableDirector { get; private set; }

		[field: SerializeField]
		public PlayableAsset StartPlayableAsset { get; private set; }

		[field: SerializeField]
		public PlayableAsset ZoomPlayableAsset { get; private set; }

		[field: SerializeField]
		public PlayableAsset FinishPlayableAsset { get; private set; }

		[field: SerializeField]
		public Event StartIntroEvent { get; private set; }

		private void Awake()
		{
		}
	}
}
