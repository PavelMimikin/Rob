using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth
{
	public struct DeletePersistentAuthOptions
	{
		public Utf8String RefreshToken
		{
			[IsReadOnly]
			get;
			set; }
	}
}
