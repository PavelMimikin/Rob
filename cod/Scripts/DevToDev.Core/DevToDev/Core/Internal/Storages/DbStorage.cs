using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DevToDev.Core.External.Dependencies.Database;
using DevToDev.Core.External.Dependencies.Settings;
using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.Internal.Storages.Migration;

namespace DevToDev.Core.Internal.Storages
{
	internal sealed class DbStorage : IStorage, IReleasable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public string appKey;

			public DbStorage _003C_003E4__this;

			private TaskAwaiter<bool> _003C_003Eu__1;

			private TaskAwaiter _003C_003Eu__2;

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

		private IDatabase database;

		private IMigrator migrator;

		private IStorageSettings storageSettings;

		private string applicationKey;

		public bool IsInitialized { get; private set; }

		public string GetSdkFolderPath()
		{
			return null;
		}

		public DbStorage(IDatabase database, IMigrator migrator, IStorageSettings storageSettings)
		{
		}

		public void Release()
		{
		}

		[AsyncStateMachine(typeof(_003CInitialize_003Ed__11))]
		public Task Initialize(string appKey)
		{
			return null;
		}

		public IRepository<TModel> CreateRepository<TModel>(string tableName) where TModel : DbModel, new()
		{
			return null;
		}
	}
}
