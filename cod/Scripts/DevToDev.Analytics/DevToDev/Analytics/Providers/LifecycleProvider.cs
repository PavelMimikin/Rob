using System;
using System.Runtime.CompilerServices;
using DevToDev.Core.External.Dependencies.Providers;
using DevToDev.Core.External.Tools.Inject;

namespace DevToDev.Analytics.Providers
{
	internal class LifecycleProvider : ILifecycleProvider, IReleasable
	{
		public event Action OnApplicationStart
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action OnApplicationEnterForeground
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action OnApplicationEnterBackground
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action OnApplicationStop
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void Release()
		{
		}

		public bool ValidateReadinessForInitialization()
		{
			return false;
		}

		public void Initialize()
		{
		}
	}
}
