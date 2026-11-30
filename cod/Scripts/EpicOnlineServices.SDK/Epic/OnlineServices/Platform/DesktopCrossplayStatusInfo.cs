using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Platform
{
	public struct DesktopCrossplayStatusInfo
	{
		public DesktopCrossplayStatus Status
		{
			[IsReadOnly]
			get;
			set; }

		public int ServiceInitResult
		{
			[IsReadOnly]
			get;
			set; }
	}
}
