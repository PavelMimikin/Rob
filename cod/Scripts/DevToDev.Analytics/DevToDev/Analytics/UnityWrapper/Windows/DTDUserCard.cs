using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace DevToDev.Analytics.UnityWrapper.Windows
{
	internal static class DTDUserCard
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGet_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<object> _003C_003Et__builder;

			public string key;

			private ConfiguredTaskAwaitable<object>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		static DTDUserCard()
		{
		}

		public static void SetCheater(bool value)
		{
		}

		public static void SetTester(bool value)
		{
		}

		[AsyncStateMachine(typeof(_003CGet_003Ed__3))]
		public static Task<object> Get(string key)
		{
			return null;
		}

		public static void Set(string key, bool value)
		{
		}

		public static void Set(string key, long value)
		{
		}

		public static void Set(string key, double value)
		{
		}

		public static void Set(string key, string value)
		{
		}

		public static void Unset(params string[] keys)
		{
		}

		public static void Increment(string key, long value)
		{
		}

		public static void Increment(string key, double value)
		{
		}

		public static void ClearUser()
		{
		}
	}
}
