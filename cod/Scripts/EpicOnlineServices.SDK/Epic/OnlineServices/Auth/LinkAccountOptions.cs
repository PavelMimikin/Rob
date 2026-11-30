using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth
{
	public struct LinkAccountOptions
	{
		public LinkAccountFlags LinkAccountFlags
		{
			[IsReadOnly]
			get;
			set; }

		public ContinuanceToken ContinuanceToken
		{
			[IsReadOnly]
			get;
			set; }

		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
