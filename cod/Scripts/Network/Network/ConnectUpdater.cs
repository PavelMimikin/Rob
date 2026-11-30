using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Analytics.Providers;
using Core;
using Core.Updater;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Framework.Http.Dns;
using Framework.Http.Ping;
using Framework.Http.Selector;
using Framework.Value.Values;
using Game.Global.Models;
using GameStates;
using Network.Config;
using Network.Connection;

namespace Network
{
	public abstract class ConnectUpdater : IUpdater
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass27_0
		{
			public ConnectUpdater _003C_003E4__this;

			public string host;

			public int dnsAttempts;

			internal IAwaiter<IEither<DnsError, IReadOnlyList<IPAddress>>> _003CGetAddresses_003Eb__0()
			{
				return null;
			}

			internal bool _003CGetAddresses_003Eb__1(DnsError _)
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass28_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct _003C_003CConnectInternal_003Eb__0_003Ed : IAsyncStateMachine
			{
				public int _003C_003E1__state;

				public AsyncBuilder<IEither<int, Unit>> _003C_003Et__builder;

				public _003C_003Ec__DisplayClass28_0 _003C_003E4__this;

				private object _003C_003Eu__1;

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

			public int connectAttempts;

			public ConnectUpdater _003C_003E4__this;

			public IPAddress address;

			public int port;

			public string host;

			public string destination;

			[AsyncStateMachine(typeof(_003C_003CConnectInternal_003Eb__0_003Ed))]
			internal IAwaiter<IEither<int, Unit>> _003CConnectInternal_003Eb__0()
			{
				return null;
			}

			internal bool _003CConnectInternal_003Eb__1(int _)
			{
				return false;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CAttemptWhile_003Ed__32<TLeft, TRight> : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<TLeft, TRight>> _003C_003Et__builder;

			public ConnectUpdater _003C_003E4__this;

			public TimeSpan delay;

			public Func<IAwaiter<IEither<TLeft, TRight>>> awaiter;

			public Func<TLeft, bool> condition;

			private bool _003CisFirstAttempt_003E5__2;

			private object _003C_003Eu__1;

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
		private struct _003CConnect_003Ed__21 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ConnectUpdater _003C_003E4__this;

			private bool _003CisProxy_003E5__2;

			private string _003Chost_003E5__3;

			private int _003Cport_003E5__4;

			private string _003Cdestination_003E5__5;

			private string _003Ctoken_003E5__6;

			private object _003C_003Eu__1;

			[TupleElementNames(new string[] { "Address", "IsProxy" })]
			private List<ValueTuple<IPAddress, bool>>.Enumerator _003C_003E7__wrap6;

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
		private struct _003CConnectInternal_003Ed__28 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<string, Unit>> _003C_003Et__builder;

			public ConnectUpdater _003C_003E4__this;

			public IPAddress address;

			public int port;

			public string host;

			public string destination;

			public bool isProxyAddress;

			private _003C_003Ec__DisplayClass28_0 _003C_003E8__1;

			public string peer;

			public string token;

			private object _003C_003Eu__1;

			private string _003Creason_003E5__2;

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
		private struct _003CGetAddresses_003Ed__27 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<List<IPAddress>> _003C_003Et__builder;

			public ConnectUpdater _003C_003E4__this;

			public string host;

			private _003C_003Ec__DisplayClass27_0 _003C_003E8__1;

			private object _003C_003Eu__1;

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
		private struct _003CInterruptByTargetChange_003Ed__30 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<string, Unit>> _003C_003Et__builder;

			public ConnectUpdater _003C_003E4__this;

			private object _003C_003Eu__1;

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
		private struct _003CStartHost_003Ed__25 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<string, Unit>> _003C_003Et__builder;

			public ConnectUpdater _003C_003E4__this;

			public AddressFamily addressFamily;

			public string host;

			public bool isProxyAddress;

			private object _003C_003Eu__1;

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

		private const string _targetChangedReason = "target_changed";

		protected readonly RoomConnectionInfo _connectionInfo;

		private readonly ClientHost _host;

		private readonly IPeerConnection _peerConnection;

		private readonly ConnectionState _connectionState;

		private readonly NetworkConfig _networkConfig;

		private readonly IDns _dns;

		private readonly IPing _unityPing;

		private readonly ConnectGameLoggerModel _connectGameLoggerModel;

		private readonly IScheduler _scheduler;

		private readonly ProxyAddressesModel _proxyAddressesModel;

		private readonly ISelector<IPAddress> _addressSelector;

		private readonly bool _isProxyPreferredByCountry;

		private readonly HashSet<int> _analyticsHandledCodes;

		private readonly IFluentAnalyticsBatchProvider _analyticsBatchProvider;

		private readonly string _analyticsSessionId;

		private readonly HashSet<string> _unstableDirectHosts;

		private string _directAuthorizedHost;

		private long _directAuthorizedAt;

		private bool NeedConnect
		{
			get
			{
				return false;
			}
		}

		protected abstract bool NeedConnectSpecial { get; }

		protected ConnectUpdater(ClientHost host, IPeerConnection peerConnection, ConnectionState connectionState, RoomConnectionInfo connectionInfo, NetworkConfig networkConfig, IDns dns, IPing unityPing, ConnectGameLoggerModel connectGameLoggerModel, IScheduler scheduler, ProxyAddressesModel proxyAddressesModel, bool isProxyPreferredByCountry, ISelector<IPAddress> addressSelector, IFluentAnalyticsBatchProvider analyticsBatchProvider, string analyticsSessionId)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CConnect_003Ed__21))]
		private void Connect()
		{
		}

		private void RememberAuthorization(string host, bool isProxy)
		{
		}

		private void MarkDirectHostUnstableIfConnectionLostQuickly(string host)
		{
		}

		private static long GetNowMs()
		{
			return 0L;
		}

		[AsyncStateMachine(typeof(_003CStartHost_003Ed__25))]
		private IAwaiter<IEither<string, Unit>> StartHost(string host, bool isProxyAddress, AddressFamily addressFamily)
		{
			return null;
		}

		private IEither<string, Unit> HostStartFailed(string host, bool isProxyAddress, AddressFamily addressFamily, string reason)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CGetAddresses_003Ed__27))]
		private IAwaiter<List<IPAddress>> GetAddresses(string host)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CConnectInternal_003Ed__28))]
		private IAwaiter<IEither<string, Unit>> ConnectInternal(string host, IPAddress address, int port, string destination, string peer, string token, bool isProxyAddress)
		{
			return null;
		}

		private bool IsTargetChanged(string host, int port, string destination)
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003CInterruptByTargetChange_003Ed__30))]
		private IAwaiter<IEither<string, Unit>> InterruptByTargetChange()
		{
			return null;
		}

		private static string GetReason(IValue value)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CAttemptWhile_003Ed__32<, >))]
		private IAwaiter<IEither<TLeft, TRight>> AttemptWhile<TLeft, TRight>(Func<IAwaiter<IEither<TLeft, TRight>>> awaiter, Func<TLeft, bool> condition, TimeSpan delay)
		{
			return null;
		}

		private void SendConnectionSucceeded(string host, bool isProxy)
		{
		}

		private void SendConnectionFailed(string host, bool isProxy, string error)
		{
		}

		protected abstract void AuthorizeSucceeded();

		protected abstract void AuthorizeFailed();
	}
}
