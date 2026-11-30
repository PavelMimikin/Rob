using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace Game.Global
{
	public static class LocalizationApplier
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadLocalization_003Ed__2 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<Locale> _003C_003Et__builder;

			public string localeId;

			private TaskAwaiter<LocalizationSettings> _003C_003Eu__1;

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

		public static Locale GetStartupLocale()
		{
			return null;
		}

		public static bool TryGetByLocale<T>(IEnum<T> descriptions, Locale locale, out T description) where T : class, IEnumItem
		{
			description = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003CLoadLocalization_003Ed__2))]
		public static Task<Locale> LoadLocalization(string localeId)
		{
			return null;
		}
	}
}
