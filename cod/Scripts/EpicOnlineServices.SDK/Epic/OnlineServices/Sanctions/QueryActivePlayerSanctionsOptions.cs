using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sanctions
{
	public struct QueryActivePlayerSanctionsOptions
	{
		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
