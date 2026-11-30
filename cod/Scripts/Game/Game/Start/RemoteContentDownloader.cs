using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Game.ReloadAddressablesDialog;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace Game.Start
{
	public class RemoteContentDownloader
	{
		private enum Size
		{
			B = 0,
			Kb = 1,
			Mb = 2,
			Gb = 3,
			Tb = 4
		}

		[CompilerGenerated]
		private sealed class _003CAnimateProgress_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AsyncOperationHandle handle;

			public RemoteContentDownloader _003C_003E4__this;

			private float _003Csize_003E5__2;

			private string _003CmeasureStr_003E5__3;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CAnimateProgress_003Ed__9(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CDownloadAndCache_003Ed__8 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<StartGameError, Unit>> _003C_003Et__builder;

			public IList<IResourceLocation> resourceLocations;

			public StartLoadingModel startLoadingModel;

			public RemoteContentDownloader _003C_003E4__this;

			private bool _003CisLoaded_003E5__2;

			private AsyncOperationHandle _003CdownloadHandle_003E5__3;

			private TaskAwaiter<long> _003C_003Eu__1;

			private TaskAwaiter<object> _003C_003Eu__2;

			private object _003C_003Eu__3;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CFetchCatalogUpdates_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<string, List<string>>> _003C_003Et__builder;

			private int _003Ci_003E5__2;

			private AsyncOperationHandle<List<string>> _003CcheckHandle_003E5__3;

			private TaskAwaiter<List<string>> _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CHasContentToDownload_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<ValueTuple<long, IEither<Unit, IList<IResourceLocation>>>> _003C_003Et__builder;

			private IList<IResourceLocation> _003Clocations_003E5__2;

			private TaskAwaiter<IList<IResourceLocation>> _003C_003Eu__1;

			private TaskAwaiter<long> _003C_003Eu__2;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CUpdateCatalogs_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<StartGameError, Unit>> _003C_003Et__builder;

			private List<string> _003CupdatedCatalogs_003E5__2;

			private object _003C_003Eu__1;

			private int _003Ci_003E5__3;

			private AsyncOperationHandle<List<IResourceLocator>> _003CupdateHandle_003E5__4;

			private TaskAwaiter<List<IResourceLocator>> _003C_003Eu__2;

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

		private const int TRY_COUNT = 3;

		private readonly StartLoadingModel _loadingModel;

		private readonly IScheduler _scheduler;

		private readonly ReloadAddressablesDialogModel _reloadAddressablesDialogModel;

		public RemoteContentDownloader(StartLoadingModel loadingModel, IScheduler scheduler, ReloadAddressablesDialogModel reloadAddressablesDialogModel)
		{
		}

		[AsyncStateMachine(typeof(_003CUpdateCatalogs_003Ed__5))]
		public IAwaiter<IEither<StartGameError, Unit>> UpdateCatalogs()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CFetchCatalogUpdates_003Ed__6))]
		private static IAwaiter<IEither<string, List<string>>> FetchCatalogUpdates()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CHasContentToDownload_003Ed__7))]
		public IAwaiter<ValueTuple<long, IEither<Unit, IList<IResourceLocation>>>> HasContentToDownload()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CDownloadAndCache_003Ed__8))]
		public IAwaiter<IEither<StartGameError, Unit>> DownloadAndCache(IList<IResourceLocation> resourceLocations, StartLoadingModel startLoadingModel)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CAnimateProgress_003Ed__9))]
		private IEnumerator AnimateProgress(AsyncOperationHandle handle)
		{
			return null;
		}
	}
}
