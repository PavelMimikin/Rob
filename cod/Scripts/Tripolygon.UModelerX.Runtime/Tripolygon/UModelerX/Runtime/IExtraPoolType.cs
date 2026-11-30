using System;

namespace Tripolygon.UModelerX.Runtime
{
	public interface IExtraPoolType
	{
		Type GetPrimaryElemPoolType();

		Type GetElemType();
	}
}
