using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI
{
	public struct PauseSocialOverlayOptions
	{
		public bool IsPaused
		{
			[IsReadOnly]
			get;
			set; }
	}
}
