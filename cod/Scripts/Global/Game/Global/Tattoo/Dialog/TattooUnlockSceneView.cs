using Cinemachine;
using Game.Global.SoundEmit;
using Models.References.Character.Customizer;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Game.Global.Tattoo.Dialog
{
	public class TattooUnlockSceneView : MonoBehaviour
	{
		[SerializeField]
		private CinemachineVirtualCamera _dollyCamera;

		private CinemachineTrackedDolly _trackedDolly;

		private CharacterSexDescription _sexDescription;

		[field: Header("References")]
		[field: SerializeField]
		public Camera Camera { get; private set; }

		[field: SerializeField]
		public CinemachineSmoothPath DollyPath { get; private set; }

		[field: SerializeField]
		public PlayableDirector PlayableDirector { get; private set; }

		[field: Space]
		[field: SerializeField]
		public CharacterTattooUnlockCustomizationView MaleView { get; private set; }

		[field: SerializeField]
		public CharacterTattooUnlockCustomizationView FemaleView { get; private set; }

		[field: Space]
		[field: SerializeField]
		public SoundEmitterView SoundEmitter { get; private set; }

		private CharacterTattooUnlockCustomizationView ActiveCharacter
		{
			get
			{
				return null;
			}
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		public void SetActive(bool state)
		{
		}

		public void Play()
		{
		}

		public void Stop()
		{
		}

		public void SetSexDescription(CharacterSexDescription sexDescription)
		{
		}

		public void SetTimeline(TimelineAsset timelineAsset)
		{
		}

		public void SetTattooUnlockDescription(TattooUnlockAnimationViewDescription unlockViewDescription, Texture2D subsegmentMask)
		{
		}

		public void SetTattooUnlockProgress(float progress)
		{
		}
	}
}
