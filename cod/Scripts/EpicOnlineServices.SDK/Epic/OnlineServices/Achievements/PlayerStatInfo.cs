using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements
{
	public struct PlayerStatInfo
	{
		public Utf8String Name
		{
			[IsReadOnly]
			get;
			set; }

		public int CurrentValue
		{
			[IsReadOnly]
			get;
			set; }

		public int ThresholdValue
		{
			[IsReadOnly]
			get;
			set; }
	}
}
