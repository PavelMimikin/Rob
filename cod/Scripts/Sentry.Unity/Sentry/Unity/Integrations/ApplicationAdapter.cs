using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Sentry.Unity.Integrations
{
	[NullableContext(1)]
	[Nullable(0)]
	public sealed class ApplicationAdapter : IApplication
	{
		public static readonly ApplicationAdapter Instance;

		public string ActiveSceneName
		{
			get
			{
				return null;
			}
		}

		public bool IsEditor
		{
			get
			{
				return false;
			}
		}

		public string ProductName
		{
			get
			{
				return null;
			}
		}

		public string Version
		{
			get
			{
				return null;
			}
		}

		public string BuildGUID
		{
			get
			{
				return null;
			}
		}

		public string UnityVersion
		{
			get
			{
				return null;
			}
		}

		public string PersistentDataPath
		{
			get
			{
				return null;
			}
		}

		public RuntimePlatform Platform
		{
			get
			{
				return (RuntimePlatform)0;
			}
		}

		[Nullable(2)]
		public event LogCallback LogMessageReceived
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
		public event Action LowMemory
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
		public event Action Quitting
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

		private ApplicationAdapter()
		{
		}

		private void OnLogMessageReceived(string condition, string stackTrace, LogType type)
		{
		}

		private void OnLowMemory()
		{
		}

		private void OnQuitting()
		{
		}
	}
}
