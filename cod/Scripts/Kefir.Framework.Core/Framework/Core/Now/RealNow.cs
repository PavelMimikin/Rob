using System;

namespace Framework.Core.Now
{
	public class RealNow : INow
	{
		private readonly DateTime _start;

		public double Get
		{
			get
			{
				return 0.0;
			}
		}
	}
}
