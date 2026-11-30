using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Equipment.Weapon
{
	[Serializable]
	public struct ForearmTwistSettings
	{
		public const float DefaultDistribution = 0.5f;

		[field: SerializeField]
		public bool Override
		{
			[IsReadOnly]
			get;
			private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float Armed
		{
			[IsReadOnly]
			get;
			private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float Aiming
		{
			[IsReadOnly]
			get;
			private set; }

		[field: SerializeField]
		public float ArmedArmTwistAngle
		{
			[IsReadOnly]
			get;
			private set; }

		[field: SerializeField]
		public float AimingArmTwistAngle
		{
			[IsReadOnly]
			get;
			private set; }

		public float Resolve(float aimingWeight)
		{
			return 0f;
		}

		public float ResolveArmTwistAngle(float aimingWeight)
		{
			return 0f;
		}
	}
}
