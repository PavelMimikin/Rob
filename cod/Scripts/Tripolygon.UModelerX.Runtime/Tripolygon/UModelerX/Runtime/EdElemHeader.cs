using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public struct EdElemHeader
	{
		public int id;

		public bool alive;

		public int deadElemStackIndex;

		public override string ToString()
		{
			return null;
		}
	}
}
