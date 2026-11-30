using System;

namespace UI
{
	internal interface IBox
	{
		object Value { get; }

		bool TryAsConvertible(out IConvertible convertible);
	}
}
