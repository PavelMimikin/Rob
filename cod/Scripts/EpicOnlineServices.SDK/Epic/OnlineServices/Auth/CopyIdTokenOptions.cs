using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth
{
	public struct CopyIdTokenOptions
	{
		public EpicAccountId AccountId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
