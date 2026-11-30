using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyItemImageInfoByIndexOptions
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

		public uint ImageInfoIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
