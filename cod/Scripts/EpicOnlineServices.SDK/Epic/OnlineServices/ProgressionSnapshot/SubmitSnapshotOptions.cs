using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.ProgressionSnapshot
{
	public struct SubmitSnapshotOptions
	{
		public uint SnapshotId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
