using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Core.Updater;
using Game.Global.UI.Map;
using Game.Shared.Models;
using Network.Connection;
using UI;
using UnityEngine;

namespace Game.Battle.Map
{
	internal class ClickPointerMapActionUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSetMarker_003Ed__18 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public MapPoint mapPoint;

			public ClickPointerMapActionUpdater _003C_003E4__this;

			private MapBuildingPoint _003CmapBuildingPoint_003E5__2;

			private TaskAwaiter<bool> _003C_003Eu__1;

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
		private struct _003CSetMessage_003Ed__24 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public ClickPointerMapActionUpdater _003C_003E4__this;

			public Vector3 point;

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
		private struct _003CUnsetMarker_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ClickPointerMapActionUpdater _003C_003E4__this;

			private TaskAwaiter<bool> _003C_003Eu__1;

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
		private struct _003CUnsetMessage_003Ed__23 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public ClickPointerMapActionUpdater _003C_003E4__this;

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

		private const float _clickDelay = 0.2f;

		private readonly MapView _mapView;

		private readonly PointerButtonView _pointerButtonView;

		private readonly IRoomConnection _roomConnectionsBattle;

		private readonly MapDialogModel _mapDialogModel;

		private readonly BattleUISoundModel _uiSoundModel;

		private readonly MapSizeModel _mapSizeModel;

		private readonly MapAreaCalculate _mapAreaCalculate;

		private readonly InputActions.CharacterControlActions _actions;

		private readonly bool _isKeyboardMouseInput;

		private IBuildingMapMarkerModel _previousBuilding;

		private bool _isProgress;

		private float _lastClickTime;

		public ClickPointerMapActionUpdater(MapDialogView mapDialogView, BattleModel battleModel, IRoomConnection roomConnectionsBattle, BattleUISoundModel uiSoundModel, MapSizeModel mapSizeModel, MapAreaCalculate mapAreaCalculate, InputActions.CharacterControlActions actions, bool isKeyboardMouseInput)
		{
		}

		public void Update()
		{
		}

		private void ShowInfoPanel(IMapMarkerModel showInfoMapMarkerModel)
		{
		}

		private void SetCustomMarker(MapPoint mapPoint)
		{
		}

		[AsyncStateMachine(typeof(_003CUnsetMarker_003Ed__17))]
		private void UnsetMarker()
		{
		}

		[AsyncStateMachine(typeof(_003CSetMarker_003Ed__18))]
		private void SetMarker(MapPoint mapPoint)
		{
		}

		private void HideBuildingInfoPanel()
		{
		}

		private Vector2 GetPointPosition(Vector2 screenPosition)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private MapPoint GetMapTerrainPoint(Vector2 screenPosition)
		{
			return null;
		}

		private MapPoint GetMapPoint(Vector2 screenPosition)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CUnsetMessage_003Ed__23))]
		private Task<bool> UnsetMessage()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CSetMessage_003Ed__24))]
		private Task<bool> SetMessage(Vector3 point)
		{
			return null;
		}
	}
}
