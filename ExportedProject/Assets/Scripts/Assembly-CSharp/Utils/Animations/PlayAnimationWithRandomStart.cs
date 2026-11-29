using UnityEngine;

namespace Utils.Animations
{
	public class PlayAnimationWithRandomStart : MonoBehaviour
	{
		[SerializeField]
		private Animation _animation;

		[SerializeField]
		private bool _useRandomStartTime;

		[Header("0 - Start animation, 1 - End animation (If UseRandomStartTime Off)")]
		[SerializeField]
		[Range(0f, 1f)]
		private float _startTime;

		private void OnEnable()
		{
		}
	}
}
