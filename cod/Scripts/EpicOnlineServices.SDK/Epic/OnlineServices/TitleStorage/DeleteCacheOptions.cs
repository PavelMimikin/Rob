using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.TitleStorage
{
	public struct DeleteCacheOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
