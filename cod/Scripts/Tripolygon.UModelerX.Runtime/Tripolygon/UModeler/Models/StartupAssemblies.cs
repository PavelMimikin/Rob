using System.Collections.Generic;
using System.Reflection;

namespace Tripolygon.UModeler.Models
{
	public static class StartupAssemblies
	{
		private static readonly HashSet<Assembly> assemblies;

		public static IEnumerable<Assembly> Items
		{
			get
			{
				return null;
			}
		}

		static StartupAssemblies()
		{
		}
	}
}
