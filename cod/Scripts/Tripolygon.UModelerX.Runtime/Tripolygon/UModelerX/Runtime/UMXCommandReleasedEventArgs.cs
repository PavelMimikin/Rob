using System;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModelerX.Runtime
{
	public class UMXCommandReleasedEventArgs : EventArgs
	{
		[CompilerGenerated]
		private readonly bool _003CBackup_003Ek__BackingField;

		public bool Backup
		{
			[CompilerGenerated]
			get
			{
				return _003CBackup_003Ek__BackingField;
			}
		}

		public UMXCommandReleasedEventArgs(bool backup)
		{
		}
	}
}
