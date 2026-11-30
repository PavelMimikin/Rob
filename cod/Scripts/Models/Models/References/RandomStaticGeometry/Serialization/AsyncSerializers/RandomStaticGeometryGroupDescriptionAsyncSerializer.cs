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
using Models.References.Colliders.Serialization.Settings;
using Models.Utils.Serialization.AsyncSerializers;
using Models.Utils.Serialization.Settings;

namespace Models.References.RandomStaticGeometry.Serialization.AsyncSerializers
{
	public class RandomStaticGeometryGroupDescriptionAsyncSerializer : IAsyncSerializer<RandomStaticGeometryGroupDescription>, ISerializer<RandomStaticGeometryGroupDescription>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryGetAsync_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, RandomStaticGeometryGroupDescription>> _003C_003Et__builder;

			public RandomStaticGeometryGroupDescriptionAsyncSerializer _003C_003E4__this;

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

		private readonly IAsyncSerializer<RandomStaticGeometryGroupItemDescription[]> _itemsSerializer;

		public RandomStaticGeometryGroupDescriptionAsyncSerializer(Action<int, Action> enqueueAsyncAction, [In][IsReadOnly] ref AsyncItemsArrayAsyncSerializerSettings itemsAsyncSettings, [In][IsReadOnly] ref CollidersDescriptionAsyncSettings collidersDescriptionAsyncSettings)
		{
		}

		public void Put(RandomStaticGeometryGroupDescription value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out RandomStaticGeometryGroupDescription value)
		{
			value = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003CTryGetAsync_003Ed__4))]
		public IAwaiter<IEither<Unit, RandomStaticGeometryGroupDescription>> TryGetAsync(IBinaryReadStream stream)
		{
			return null;
		}
	}
}
