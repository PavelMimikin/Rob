using System;
using System.Runtime.CompilerServices;
using IK;
using UnityEngine;

namespace Game.Battle.Equipment.Weapon
{
	[Serializable]
	public struct SexIKSet : ISerializationCallbackReceiver
	{
		[SerializeField]
		private AnimationIKClip[] _shotAnimations;

		[field: SerializeField]
		public AnimationIKClip BurstStartShotAnimation
		{
			[IsReadOnly]
			get;
			private set; }

		[field: SerializeField]
		public PoseIK ArmedPose
		{
			[IsReadOnly]
			get;
			private set; }

		[field: SerializeField]
		public PoseIK AimingArmedPose
		{
			[IsReadOnly]
			get;
			private set; }

		[field: SerializeField]
		public PoseIK LeftElbowPose
		{
			[IsReadOnly]
			get;
			private set; }

		[field: SerializeField]
		public PoseIK AimingLeftElbowPose
		{
			[IsReadOnly]
			get;
			private set; }

		[field: SerializeField]
		public PoseIK LeftWristPose
		{
			[IsReadOnly]
			get;
			private set; }

		[field: SerializeField]
		public PoseIK AimingLeftWristPose
		{
			[IsReadOnly]
			get;
			private set; }

		[field: SerializeField]
		public PoseIK RightWristPose
		{
			[IsReadOnly]
			get;
			private set; }

		[field: SerializeField]
		public PoseIK AimingRightWristPose
		{
			[IsReadOnly]
			get;
			private set; }

		[field: SerializeField]
		public ForearmTwistSettings ForearmTwist
		{
			[IsReadOnly]
			get;
			private set; }

		public ShuffleContainer<AnimationIKClip> ShotAnimations
		{
			[IsReadOnly]
			get;
			private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
