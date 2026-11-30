using System;
using System.Collections.Specialized;

namespace Tripolygon.UModeler.UI
{
	internal sealed class ApplicationServiceCollection : OrderedDictionary, IDisposable
	{
		private readonly Application application;

		private readonly IApplicationService[] applicationServices;

		public ApplicationServiceCollection(Application application)
		{
		}

		public void Dispose()
		{
		}

		public object GetService(Type serviceType)
		{
			return null;
		}

		private void RegisterService(IApplicationService service, Type[] serviceTypes, object instance, bool allowNull)
		{
		}

		private void RegisterElement(IApplicationService service, Type elementService, object instance, bool allowNull)
		{
		}
	}
}
