using AK.Wwise;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.SoundHandling
{
	[RequireComponent(typeof(Animator))]
	public class BodyGroundedEventView : MonoBehaviour
	{
		private const float _postDelay = 0.4f;

		private float _timeToNextPost;

		[SerializeField]
		private AkGameObj _akGameObj;

		[SerializeField]
		private Event _bodyGrounded;

		private GameObject _soundEmitter;

		private void Awake()
		{
		}

		private void BodyGrounded()
		{
		}
	}
}
