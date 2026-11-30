using AK.Wwise;
using Cinemachine;
using Game.Global.SkinCenter.Scene;
using Kefir.InspectorAttributes;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

namespace Game.Battle.Cinematic
{
	public class LocationIntroCinematicView : MonoBehaviour
	{
		private bool _exitCameraClipStartInitialized;

		private double? _exitCameraClipStart;

		private double _exitCameraClipDuration;

		[field: SerializeField]
		public bool DisableDefaultLocationName { get; private set; }

		[field: SerializeField]
		public bool ViewDynamicEntities { get; private set; }

		[field: SerializeField]
		public float LocationNameIntroDelay { get; private set; }

		[field: SerializeField]
		public PlayableDirector IntroPlayable { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Указывается, за сколько секунд до конца интро начнёт исчезать текст с уведомлением о возможности пропустить интро.", null)]
		public double LeftTimeIntroWhenHideTextInfo { get; private set; }

		[field: SerializeField]
		private CinemachineVirtualCamera[] IntroCameras { get; set; }

		[field: SerializeField]
		private CinemachineVirtualCamera ExitCamera { get; set; }

		[field: SerializeField]
		private Vector3 ExitCameraOffset { get; set; }

		[field: SerializeField]
		public SkinCenterCharacterView Male { get; private set; }

		[field: SerializeField]
		public SkinCenterCharacterView Female { get; private set; }

		[field: SerializeField]
		public StartGamePersonalInformation PersonalInformation { get; private set; }

		[field: Header("Sound")]
		[field: SerializeField]
		public Event SoundEvent { get; private set; }

		[field: SerializeField]
		public Event SkipSoundEvent { get; private set; }

		public bool HasExitTransition
		{
			get
			{
				return false;
			}
		}

		public bool HasCharacter
		{
			get
			{
				return false;
			}
		}

		public bool ShouldPrepareExitCamera(double time)
		{
			return false;
		}

		public bool ShouldReleaseExitCamera(double time)
		{
			return false;
		}

		public bool ShouldShowHud(double time)
		{
			return false;
		}

		public void BindCameraBrain(CinemachineBrain cameraBrain)
		{
		}

		public void PrepareExitCamera(Cinemachine.CameraState gameplayCameraState)
		{
		}

		private bool TryGetExitCameraClip(out double clipStart, out double clipDuration)
		{
			clipStart = default(double);
			clipDuration = default(double);
			return false;
		}

		public void ReleaseExitCamera()
		{
		}

		public bool BindScreenFader(Image screenFader)
		{
			return false;
		}
	}
}
