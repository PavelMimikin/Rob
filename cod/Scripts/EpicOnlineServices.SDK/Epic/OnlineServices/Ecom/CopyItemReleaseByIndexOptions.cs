using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyItemReleaseByIndexOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ItemId
		{
			[IsReadOnly]
			get;
			set; }

		public uint ReleaseIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
