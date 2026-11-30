using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct UserLoginInfo
	{
		public Utf8String DisplayName
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String NsaIdToken
		{
			[IsReadOnly]
			get;
			set; }
	}
}
