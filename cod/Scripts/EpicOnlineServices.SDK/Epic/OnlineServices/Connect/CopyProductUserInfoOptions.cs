using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct CopyProductUserInfoOptions
	{
		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
