using System;
using System.Runtime.CompilerServices;
using Tripolygon.UModeler.UI;

namespace Tripolygon.UModelerX.Runtime
{
	public struct UMXCommandContext : IServiceProvider
	{
		public bool IsRedoing
		{
			[IsReadOnly]
			get;
			set; }

		public ICommand Root
		{
			[IsReadOnly]
			get;
			set; }

		public Application Application
		{
			[IsReadOnly]
			get;
			set; }

		public object GetService(Type serviceType)
		{
			return null;
		}
	}
}
