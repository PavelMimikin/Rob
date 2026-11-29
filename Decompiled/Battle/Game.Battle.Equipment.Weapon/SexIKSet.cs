using System;
using IK;
using UnityEngine;

namespace Game.Battle.Equipment.Weapon;

[Serializable]
public struct SexIKSet : ISerializationCallbackReceiver
{
	[SerializeField]
	private AnimationIKClip[] _shotAnimations;

	[field: SerializeField]
	public AnimationIKClip BurstStartShotAnimation { get; private set; }

	[field: SerializeField]
	public PoseIK ArmedPose { get; private set; }

	[field: SerializeField]
	public PoseIK AimingArmedPose { get; private set; }

	[field: SerializeField]
	public PoseIK LeftElbowPose { get; private set; }

	[field: SerializeField]
	public PoseIK AimingLeftElbowPose { get; private set; }

	[field: SerializeField]
	public PoseIK LeftWristPose { get; private set; }

	[field: SerializeField]
	public PoseIK AimingLeftWristPose { get; private set; }

	[field: SerializeField]
	public PoseIK RightWristPose { get; private set; }

	[field: SerializeField]
	public PoseIK AimingRightWristPose { get; private set; }

	[field: SerializeField]
	public ForearmTwistSettings ForearmTwist { get; private set; }

	public ShuffleContainer<AnimationIKClip> ShotAnimations { get; private set; }

	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
	}

	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
	}
}
