using System;

namespace Tripolygon.UModeler.UI
{
	public abstract class ApplicationServiceBase : IApplicationService, IDisposable
	{
		private Application application;

		private bool canDispose;

		private bool isDisposed;

		protected Application Application
		{
			get
			{
				return null;
			}
		}

		protected abstract void OnInitialize(bool isReloading, bool isPlaying);

		protected abstract void OnRelease(bool isReloading);

		protected virtual object OnCreate(Application application)
		{
			return null;
		}

		protected virtual void OnDispose()
		{
		}

		private void Application_Initialized(object sender, ApplicationInitializedEventArgs e)
		{
		}

		private void Application_Released(object sender, ApplicationReleasedEventArgs e)
		{
		}

		object IApplicationService.Create(Application application)
		{
			return null;
		}

		void IDisposable.Dispose()
		{
		}
	}
}
