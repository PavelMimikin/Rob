using System;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.BinaryStream;
using Framework.Core.Either;
using Framework.Core.Unit;
using Framework.Rpc.Serializer;
using Models.Physics.Serialization.Settings;
using Models.Physics.Shapes.Data;
using Models.Utils.Serialization.AsyncSerializers;

namespace Models.Physics.Serialization.AsyncSerializers
{
	public class PhysicsTerrainShapeDataAsyncSerializer : IAsyncSerializer<TerrainShapeData>, ISerializer<TerrainShapeData>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryGetAsync_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, TerrainShapeData>> _003C_003Et__builder;

			public IBinaryReadStream stream;

			public PhysicsTerrainShapeDataAsyncSerializer _003C_003E4__this;

			private IEither<Unit, float[]> _003CgetHeightDataResult_003E5__2;

			private IEither<Unit, float[]> _003CgetSpatialTreeDataResult_003E5__3;

			private IEither<Unit, byte[]> _003CgetSurfaceTypeDataResult_003E5__4;

			private IEither<Unit, float[]> _003CgetEdgeAnglesDataResult_003E5__5;

			private IEither<Unit, byte[]> _003CgetRuntimeSurfaceTypeDataResult_003E5__6;

			private float _003CsizeX_003E5__7;

			private float _003CsizeZ_003E5__8;

			private int _003CverticesCountX_003E5__9;

			private int _003CverticesCountZ_003E5__10;

			private float _003Cthickness_003E5__11;

			private float _003Crestitution_003E5__12;

			private float _003Cfriction_003E5__13;

			private Vector3 _003CaabbOffsetMin_003E5__14;

			private Vector3 _003CaabbOffsetMax_003E5__15;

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

		private readonly IAsyncSerializer<float[]> _floatArraySerializer;

		private readonly IAsyncSerializer<byte[]> _byteArraySerializer;

		private readonly ISerializer<Vector3> _vector3Serializer;

		public PhysicsTerrainShapeDataAsyncSerializer()
		{
		}

		public PhysicsTerrainShapeDataAsyncSerializer(Action<int, Action> enqueueAsyncAction, [In][IsReadOnly] ref PhysicsTerrainShapeDataAsyncSettings asyncSettings)
		{
		}

		public void Put(TerrainShapeData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out TerrainShapeData value)
		{
			value = default(TerrainShapeData);
			return false;
		}

		[AsyncStateMachine(typeof(_003CTryGetAsync_003Ed__7))]
		public IAwaiter<IEither<Unit, TerrainShapeData>> TryGetAsync(IBinaryReadStream stream)
		{
			return null;
		}
	}
}
