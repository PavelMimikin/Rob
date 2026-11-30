using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Stats
{
	public struct IngestStatOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public IngestData[] Stats
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
