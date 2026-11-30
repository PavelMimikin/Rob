using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Entities.Player.BattleAssistance
{
	public class BattleAssistanceTargetModel
	{
		[CompilerGenerated]
		private readonly BattleAssistanceTargetPointModel _003CMainTargetPointModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<BattleAssistanceTargetPointModel> _003CAdditionalTargetPointModels_003Ek__BackingField;

		private readonly BattleAssistanceTargetView _view;

		public float DistanceToPlayer { get; set; }

		public bool IsInScreenRange { get; set; }

		public bool CheckAdditionalPoints { get; set; }

		public BattleAssistanceTargetPointModel MainTargetPointModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMainTargetPointModel_003Ek__BackingField;
			}
		}

		public HashSet<BattleAssistanceTargetPointModel> AdditionalTargetPointModels
		{
			[CompilerGenerated]
			get
			{
				return _003CAdditionalTargetPointModels_003Ek__BackingField;
			}
		}

		public Vector3 WorldCenterPoint
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public BattleAssistanceTargetModel(BattleAssistanceTargetView battleAssistanceTargetView)
		{
		}

		public void Reset()
		{
		}
	}
}
