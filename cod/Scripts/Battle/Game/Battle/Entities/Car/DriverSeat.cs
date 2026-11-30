using System;
using UnityEngine;

namespace Game.Battle.Entities.Car
{
	[Serializable]
	public struct DriverSeat
	{
		public Transform LeftHandIK_Target;

		public Transform LeftHandIK_Hint;

		public Transform RightHandIK_Target;

		public Transform RightHandIK_Hint;
	}
}
