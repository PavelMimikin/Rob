using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct LinkAccountOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public ContinuanceToken ContinuanceToken
		{
			[IsReadOnly]
			get;
			set; }
	}
}
