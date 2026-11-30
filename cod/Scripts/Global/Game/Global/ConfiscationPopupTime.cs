using System;
using UI;

namespace Game.Global
{
	[Serializable]
	public struct ConfiscationPopupTime
	{
		[TimestampToDateTime]
		public int AfterTime;

		[TimestampToDateTime]
		public int EachTime;
	}
}
