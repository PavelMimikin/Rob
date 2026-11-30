using System;

namespace Epic.OnlineServices.UI
{
	internal struct SetToggleFriendsButtonOptionsInternal : ISettable<SetToggleFriendsButtonOptions>, IDisposable
	{
		private int m_ApiVersion;

		private InputStateButtonFlags m_ButtonCombination;

		public void Set(ref SetToggleFriendsButtonOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
