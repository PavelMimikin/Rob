using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.KWS
{
	public struct CopyPermissionByIndexOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public uint Index
		{
			[IsReadOnly]
			get;
			set; }
	}
}
