using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct VerifyIdTokenOptions
	{
		public IdToken? IdToken
		{
			[IsReadOnly]
			get;
			set; }
	}
}
