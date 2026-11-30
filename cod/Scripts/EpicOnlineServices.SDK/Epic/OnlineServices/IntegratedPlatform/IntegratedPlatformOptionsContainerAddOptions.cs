using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.IntegratedPlatform
{
	public struct IntegratedPlatformOptionsContainerAddOptions
	{
		public Options? Options
		{
			[IsReadOnly]
			get;
			set; }
	}
}
