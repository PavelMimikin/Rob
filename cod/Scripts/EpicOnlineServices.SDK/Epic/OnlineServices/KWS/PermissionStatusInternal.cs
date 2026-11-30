using System;

namespace Epic.OnlineServices.KWS
{
	internal struct PermissionStatusInternal : IGettable<PermissionStatus>
	{
		private int m_ApiVersion;

		private IntPtr m_Name;

		private KWSPermissionStatus m_Status;

		public void Get(out PermissionStatus other)
		{
			other = default(PermissionStatus);
		}
	}
}
