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
using Models.References.Colliders;
using Models.References.Colliders.Serialization.Settings;
using Models.Utils.Serialization.AsyncSerializers;

namespace Models.References.RandomStaticGeometry.Serialization.AsyncSerializers
{
	public class RandomStaticGeometryGroupItemDescriptionAsyncSerializer : IAsyncSerializer<RandomStaticGeometryGroupItemDescription>, ISerializer<RandomStaticGeometryGroupItemDescription>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryGetAsync_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, RandomStaticGeometryGroupItemDescription>> _003C_003Et__builder;

			public IBinaryReadStream stream;

			public RandomStaticGeometryGroupItemDescriptionAsyncSerializer _003C_003E4__this;

			private int _003Cweight_003E5__2;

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

		private readonly IAsyncSerializer<CollidersDescription> _collidersDescriptionSerializer;

		public RandomStaticGeometryGroupItemDescriptionAsyncSerializer(Action<int, Action> enqueueAsyncAction, [In][IsReadOnly] ref CollidersDescriptionAsyncSettings collidersDescriptionAsyncSettings)
		{
		}

		public void Put(RandomStaticGeometryGroupItemDescription value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out RandomStaticGeometryGroupItemDescription value)
		{
			value = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003CTryGetAsync_003Ed__4))]
		public IAwaiter<IEither<Unit, RandomStaticGeometryGroupItemDescription>> TryGetAsync(IBinaryReadStream stream)
		{
			return null;
		}
	}
}
