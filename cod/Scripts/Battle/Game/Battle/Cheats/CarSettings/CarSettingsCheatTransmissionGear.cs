using System;

namespace Game.Battle.Cheats.CarSettings
{
	[Serializable]
	public struct CarSettingsCheatTransmissionGear
	{
		public float ShiftDownVelocityNormalized;

		public float ShiftUpVelocityNormalized;

		public float AccelerationNormalized;
	}
}
