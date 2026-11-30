using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Models.InteractEntity;
using Models.Models.PositionModel;

namespace Models.Models.SubscribeEntity
{
	public class SubscribeEntityModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<int, bool> _003CPlayerFilter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<int, bool> _003CShouldCheckDistance_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPositionModel _003CPositionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CStartSubscribeSqrDistance_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CStopSubscribeSqrDistance_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CNeedRaycastOnStartSubscribe_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<int> _003CSubscribers_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public Func<int, bool> PlayerFilter
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerFilter_003Ek__BackingField;
			}
		}

		public Func<int, bool> ShouldCheckDistance
		{
			[CompilerGenerated]
			get
			{
				return _003CShouldCheckDistance_003Ek__BackingField;
			}
		}

		public IPositionModel PositionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPositionModel_003Ek__BackingField;
			}
		}

		public float StartSubscribeSqrDistance
		{
			[CompilerGenerated]
			get
			{
				return _003CStartSubscribeSqrDistance_003Ek__BackingField;
			}
		}

		public float StopSubscribeSqrDistance
		{
			[CompilerGenerated]
			get
			{
				return _003CStopSubscribeSqrDistance_003Ek__BackingField;
			}
		}

		public bool NeedRaycastOnStartSubscribe
		{
			[CompilerGenerated]
			get
			{
				return _003CNeedRaycastOnStartSubscribe_003Ek__BackingField;
			}
		}

		public HashSet<int> Subscribers
		{
			[CompilerGenerated]
			get
			{
				return _003CSubscribers_003Ek__BackingField;
			}
		}

		public SubscribeEntityModel(int id, Func<int, bool> playerFilter, IPositionModel positionModel, IInteractEntityModel interactEntityModel, float startDistance, float offset, bool needRaycastOnStartSubscribe = true, Func<int, bool> shouldCheckDistance = null)
		{
		}
	}
}
