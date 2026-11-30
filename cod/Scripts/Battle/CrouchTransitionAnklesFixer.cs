using UnityEngine;

public class CrouchTransitionAnklesFixer : MonoBehaviour
{
	[SerializeField]
	private Animator _charAnimator;

	[SerializeField]
	private AnimationCurve _ankleInfluencer;

	[SerializeField]
	private float _ankleCorrection;

	[SerializeField]
	private Transform[] _ankles;

	private void LateUpdate()
	{
	}
}
