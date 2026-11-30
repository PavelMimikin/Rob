using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Timer;

namespace Framework.Core.Timers
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
	public class TimerComparer : Comparer<ITimerInfo>
	{
		public override int Compare(ITimerInfo first, ITimerInfo second)
		{
			return 0;
		}
	}
}
