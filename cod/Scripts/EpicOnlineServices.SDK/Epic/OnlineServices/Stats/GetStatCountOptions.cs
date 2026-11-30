using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Stats
{
	public struct GetStatCountOptions
	{
		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
