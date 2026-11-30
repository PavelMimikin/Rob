using System;
using System.Diagnostics;
using Framework.Core.Now;

namespace ClientCore.Time
{
	public class StopwatchNow : INow, IDisposable
	{
		private readonly DateTime _start;

		private readonly Stopwatch _watch;

		private readonly double _appStart;

		public double Get
		{
			get
			{
				return 0.0;
			}
		}

		public void Dispose()
		{
		}
	}
}
