using AK.Wwise;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	public class RtpcSoundSliderView : MonoBehaviour
	{
		[field: SerializeField]
		public RTPC Rtpc { get; private set; }

		[field: SerializeField]
		public Slider Slider { get; private set; }
	}
}
