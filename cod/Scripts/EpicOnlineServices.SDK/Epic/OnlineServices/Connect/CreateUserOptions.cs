using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct CreateUserOptions
	{
		public ContinuanceToken ContinuanceToken
		{
			[IsReadOnly]
			get;
			set; }
	}
}
