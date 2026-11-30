using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sanctions
{
	public struct GetPlayerSanctionCountOptions
	{
		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
