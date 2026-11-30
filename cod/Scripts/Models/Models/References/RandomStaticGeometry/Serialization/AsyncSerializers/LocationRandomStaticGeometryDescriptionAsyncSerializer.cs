using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.BinaryStream;
using Framework.Core.Either;
using Framework.Core.Unit;
using Framework.Rpc.Serializer;
using Models.References.RandomStaticGeometry.Serialization.Settings;
using Models.Utils.Serialization.AsyncSerializers;

namespace Models.References.RandomStaticGeometry.Serialization.AsyncSerializers
{
	public class LocationRandomStaticGeometryDescriptionAsyncSerializer : IAsyncSerializer<LocationRandomStaticGeometryDescription>, ISerializer<LocationRandomStaticGeometryDescription>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryGetAsync_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, LocationRandomStaticGeometryDescription>> _003C_003Et__builder;

			public LocationRandomStaticGeometryDescriptionAsyncSerializer _003C_003E4__this;

			public IBinaryReadStream stream;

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

		private readonly IAsyncSerializer<RandomStaticGeometryGroupDescription[]> _groupsSerializer;

		public LocationRandomStaticGeometryDescriptionAsyncSerializer(Action<int, Action> enqueueAsyncAction, [In][IsReadOnly] ref RandomStaticGeometrySerializationAsyncSettings asyncSettings)
		{
		}

		public void Put(LocationRandomStaticGeometryDescription value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out LocationRandomStaticGeometryDescription value)
		{
			value = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003CTryGetAsync_003Ed__4))]
		public IAwaiter<IEither<Unit, LocationRandomStaticGeometryDescription>> TryGetAsync(IBinaryReadStream stream)
		{
			return null;
		}
	}
}
