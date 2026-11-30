using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Game.Global.Settings
{
	public static class ShaderWarmupLoader
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CWarmUp_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public ShaderWarmupCombinationDescription combination;

			public ShaderWarmupViewDescriptions descriptions;

			[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
			private List<ShaderWarmupCombinationDescription>.Enumerator _003C_003E7__wrap1;

			private ShaderWarmupCombinationDescription _003Cincluded_003E5__3;

			private TaskAwaiter _003C_003Eu__1;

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

		public static bool Suppressed { get; set; }

		[AsyncStateMachine(typeof(_003CWarmUp_003Ed__4))]
		public static Task WarmUp(ShaderWarmupViewDescriptions descriptions, ShaderWarmupCombinationDescription combination)
		{
			return null;
		}
	}
}
