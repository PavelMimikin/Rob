using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements
{
	public struct StatThresholds
	{
		public Utf8String Name
		{
			[IsReadOnly]
			get;
			set; }

		public int Threshold
		{
			[IsReadOnly]
			get;
			set; }
	}
}
