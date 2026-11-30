using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct GetProductUserExternalAccountCountOptions
	{
		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
