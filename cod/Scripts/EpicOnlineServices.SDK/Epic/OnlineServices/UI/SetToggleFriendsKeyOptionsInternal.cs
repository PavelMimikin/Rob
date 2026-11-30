using System;

namespace Epic.OnlineServices.UI
{
	internal struct SetToggleFriendsKeyOptionsInternal : ISettable<SetToggleFriendsKeyOptions>, IDisposable
	{
		private int m_ApiVersion;

		private KeyCombination m_KeyCombination;

		public void Set(ref SetToggleFriendsKeyOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
