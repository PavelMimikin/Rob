using System;
using UnityEngine;

namespace Game.Battle.Entities.Car
{
	[Serializable]
	public struct Seat
	{
		public Transform LeftFootIKTarget;

		public Transform RightFootIKTarget;

		public Transform AntiLowSetRoofTarget;

		public Transform AntiLowSetRoofHint;

		public Transform MaskHeightLimit;
	}
}
