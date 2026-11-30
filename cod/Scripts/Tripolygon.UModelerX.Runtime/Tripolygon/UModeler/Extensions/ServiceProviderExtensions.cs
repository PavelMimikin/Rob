using System;

namespace Tripolygon.UModeler.Extensions
{
	public static class ServiceProviderExtensions
	{
		public static T GetService<T>(this IServiceProvider serviceProvider)
		{
			return default(T);
		}

		public static object GetServiceThrowable(this IServiceProvider serviceProvider, Type serviceType)
		{
			return null;
		}

		public static T GetServiceThrowable<T>(this IServiceProvider serviceProvider)
		{
			return default(T);
		}
	}
}
