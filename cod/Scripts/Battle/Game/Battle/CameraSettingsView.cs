using Cinemachine;
using UnityEngine;

namespace Game.Battle
{
	public class CameraSettingsView : MonoBehaviour
	{
		[field: SerializeField]
		public NoiseSettings NoiseSettings { get; private set; }

		[field: SerializeField]
		public float AmplitudeGain { get; private set; }
	}
}
