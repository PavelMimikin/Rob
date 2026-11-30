using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.KWS
{
	public struct GetPermissionsCountOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
