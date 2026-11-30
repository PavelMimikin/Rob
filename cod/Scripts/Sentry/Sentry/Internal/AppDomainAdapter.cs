using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class AppDomainAdapter : IAppDomain
	{
		[CompilerGenerated]
		private static readonly AppDomainAdapter _003CInstance_003Ek__BackingField;

		public static AppDomainAdapter Instance
		{
			[CompilerGenerated]
			get
			{
				return _003CInstance_003Ek__BackingField;
			}
		}

		[Nullable(2)]
		public event UnhandledExceptionEventHandler UnhandledException
		{
			[NullableContext(2)]
			[CompilerGenerated]
			add
			{
			}
			[NullableContext(2)]
			[CompilerGenerated]
			remove
			{
			}
		}

		[Nullable(2)]
		public event EventHandler ProcessExit
		{
			[NullableContext(2)]
			[CompilerGenerated]
			add
			{
			}
			[NullableContext(2)]
			[CompilerGenerated]
			remove
			{
			}
		}

		[Nullable(new byte[] { 2, 1 })]
		public event EventHandler<UnobservedTaskExceptionEventArgs> UnobservedTaskException
		{
			[CompilerGenerated]
			[param: Nullable(new byte[] { 2, 1 })]
			add
			{
			}
			[CompilerGenerated]
			[param: Nullable(new byte[] { 2, 1 })]
			remove
			{
			}
		}

		private AppDomainAdapter()
		{
		}

		private void OnProcessExit([Nullable(2)] object sender, EventArgs e)
		{
		}

		[HandleProcessCorruptedStateExceptions]
		private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
		{
		}

		[HandleProcessCorruptedStateExceptions]
		private void OnUnobservedTaskException([Nullable(2)] object sender, UnobservedTaskExceptionEventArgs e)
		{
		}
	}
}
