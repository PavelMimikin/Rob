using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Metrics
{
	public struct EndPlayerSessionOptions
	{
		public EndPlayerSessionOptionsAccountId AccountId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
