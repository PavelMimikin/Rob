using System;

namespace Framework.Core.Now;

public class RealNow : INow
{
	private readonly DateTime _start;

	public double Get => 0.0;
}
