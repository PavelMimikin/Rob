using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Content.ContentWrappers;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.U2D;

namespace Content
{
	[CreateAssetMenu(menuName = "ScriptableObjects/SpriteAtlasResolution", fileName = "SpriteAtlasGroup")]
	public class SpriteAtlasContent : ScriptableObject, INotInstantiateContent<SpriteAtlas>, ILoadedContent, ISerializationCallbackReceiver
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoad_003Ed__21 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public SpriteAtlasContent _003C_003E4__this;

			private TaskAwaiter<SpriteAtlas> _003C_003Eu__1;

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
		private struct _003CUnload_003Ed__22 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public SpriteAtlasContent _003C_003E4__this;

			private TaskAwaiter<SpriteAtlas> _003C_003Eu__1;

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

		[SerializeField]
		[Tooltip("Должны быть отсортированы по возрастанию")]
		private List<SpriteAtlasResolution> _spriteAtlasesByResolution;

		[SerializeField]
		private AssetReferenceT<SpriteAtlas> _defaultSpriteAtlas;

		[SerializeField]
		private List<string> _spriteAtlasFamily;

		private static readonly Dictionary<string, SpriteAtlasContent> Registry;

		private static readonly Dictionary<string, List<Action<SpriteAtlas>>> RequestedAtlases;

		private int _counter;

		private bool _isLoading;

		private AsyncOperationHandle<SpriteAtlas> _handle;

		public string LoadedAssetGuid { get; private set; }

		public float PercentComplete
		{
			get
			{
				return 0f;
			}
		}

		public bool IsLoaded
		{
			get
			{
				return false;
			}
		}

		public SpriteAtlas Value
		{
			get
			{
				return null;
			}
		}

		private AssetReferenceT<SpriteAtlas> PickAtlasForResolution(int resolutionHeight)
		{
			return null;
		}

		[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
		public static void Init()
		{
		}

		private static void Requested(string spriteAtlasName, Action<SpriteAtlas> callback)
		{
		}

		[AsyncStateMachine(typeof(_003CLoad_003Ed__21))]
		public Task Load()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CUnload_003Ed__22))]
		public Task Unload()
		{
			return null;
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
