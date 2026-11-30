using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.KWS
{
	public struct QueryPermissionsOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
