using System;
using UnityEngine;

namespace Game.Battle.Cheats.CarSettings
{
	[Serializable]
	public struct CarSettingsCheatUpgradesItem
	{
		[HideInInspector]
		public string Id;

		public float ForwardMaxVelocity;

		public float DriveForceAcceleration;

		public float FwLongFrictionStiffness;

		public float FwLatFrictionStiffness;

		public float BwLongFrictionStiffness;

		public float BwLatFrictionStiffness;

		public float FwBlockFrictionStiffness;

		public float BwBlockFrictionStiffness;
	}
}
