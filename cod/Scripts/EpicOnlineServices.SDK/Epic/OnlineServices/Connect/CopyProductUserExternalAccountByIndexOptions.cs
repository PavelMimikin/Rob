using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct CopyProductUserExternalAccountByIndexOptions
	{
		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }

		public uint ExternalAccountInfoIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
