using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.ProgressionSnapshot
{
	public struct EndSnapshotOptions
	{
		public uint SnapshotId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
