using System;
using System.Collections.Generic;
using System.Diagnostics;
using Game.Battle.Entities.Player.Camera;
using Game.Battle.Entities.Player.Recoil;
using Game.Battle.EntityModel.Player;
using Game.Global.DeviceScreen;
using Models.References.Location;
using UnityEngine;

namespace Game.Battle.Entities.Player.BattleAssistance.Debug
{
	public class BattleAssistanceDebugView : MonoBehaviour
	{
		[Header("Targeting")]
		[SerializeField]
		private bool _isTargetingEnabled;

		[SerializeField]
		private bool _drawMainPointRaycasts;

		[SerializeField]
		private bool _drawAdditionalPointRaycasts;

		[Space]
		[SerializeField]
		private bool _drawRegularGrid;

		[Header("Aim Assist")]
		[SerializeField]
		private bool _isAimAssistEnabled;

		[SerializeField]
		private bool _drawDirectionCorrection;

		[Header("Auto Fire")]
		[SerializeField]
		private bool _isAutoFireEnabled;

		private Camera _camera;

		private DeviceScreenModel _deviceScreenModel;

		private BattleCameraModel _battleCameraModel;

		private BattleAssistanceModel _battleAssistanceModel;

		private PlayerClientModel _playerClientModel;

		private AimAssistModel _aimAssistModel;

		private AutoFireModel _autoFireModel;

		private RecoilModel _recoilModel;

		private LocationDescription _locationDescription;

		private BattleAssistanceViewDescription _battleAssistanceViewDescription;

		private bool _isInitialized;

		public void Initialize(Camera battleCamera, DeviceScreenModel deviceScreenModel, BattleCameraModel battleCameraModel, BattleAssistanceModel battleAssistanceModel, PlayerClientModel playerClientModel, LocationDescription locationDescription, BattleAssistanceViewDescription battleAssistanceViewDescription)
		{
		}

		[Conditional("DEVELOP")]
		public void UpdateParametersCheatsOnly(bool isTargetingEnabled, bool drawMainPointRaycasts, bool drawAdditionalPointRaycasts, bool drawRegularGrid, bool isAimAssistEnabled, bool drawDirectionCorrection, bool isAutoFireEnabled)
		{
		}

		[Conditional("DEVELOP")]
		public void GetCurrentValuesCheatsOnly(List<Func<object>> values)
		{
		}

		private void OnDrawGizmos()
		{
		}

		private void DrawAimRay()
		{
		}

		private void DrawAimCircleZone()
		{
		}

		private void DrawTargetPoints(BattleAssistanceTargetModel targetModel)
		{
		}

		private void DrawTargetRaycasts(BattleAssistanceTargetModel targetModel)
		{
		}

		private void DrawRect(Vector3 worldCenterPoint, ref Rect screenRect)
		{
		}

		private void DrawAimTargetRect(BattleAssistanceTargetModel targetModel, AimAssistTargetModel aimAssistTargetModel)
		{
		}

		private void DrawAimTargetPoint()
		{
		}

		private void DrawAimCorrection()
		{
		}

		private void DrawRecoilDelta()
		{
		}

		private float GetMinDistanceDepth()
		{
			return 0f;
		}

		private void DrawAutoFireBounds(BattleAssistanceTargetModel targetModel, AutoFireTargetModel autoFireTargetModel)
		{
		}

		private void DrawRegularGrid()
		{
		}
	}
}
