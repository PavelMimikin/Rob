using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct UpdateSessionOptions
	{
		public SessionModification SessionModificationHandle
		{
			[IsReadOnly]
			get;
			set; }
	}
}
