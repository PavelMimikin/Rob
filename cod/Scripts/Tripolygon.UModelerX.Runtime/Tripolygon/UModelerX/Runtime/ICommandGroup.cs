using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public interface ICommandGroup
	{
		IEnumerable<ICommand> Commands { get; }
	}
}
