using System;
using Tripolygon.UModeler.UI;

namespace Tripolygon.UModelerX.Runtime;

public struct UMXCommandContext : IServiceProvider
{
	public bool IsRedoing { get; set; }

	public ICommand Root { get; set; }

	public Application Application { get; set; }

	public object GetService(Type serviceType)
	{
		return null;
	}
}
