using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sanctions
{
	public struct CopyPlayerSanctionByIndexOptions
	{
		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }

		public uint SanctionIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
