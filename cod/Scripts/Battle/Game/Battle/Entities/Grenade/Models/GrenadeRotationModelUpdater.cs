using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Models.Models.CharacterSlotsModel;
using Models.Models.Grenade;
using Models.Models.GrenadeOwner;
using UnityEngine;

namespace Game.Battle.Entities.Grenade.Models
{
	public class GrenadeRotationModelUpdater : UpdaterPoolItem, IUpdater
	{
		private IReadOnlyDictionary<int, BattleCharacterEntityView> _characterViews;

		private GrenadeDataInterpolationModel _grenadeDataInterpolation;

		private GrenadeCollisionPointModel _grenadeCollisionPoint;

		private GrenadeViewDescriptions _grenadeViewDescriptions;

		private GrenadeRotationModel _grenadeRotation;

		private GrenadeDrawTsModel _grenadeDrawTs;

		private GrenadeOwnerModel _grenadeOwner;

		private ICharacterSlotsModel _characterSlotsModel;

		private bool _isStarted;

		public GrenadeRotationModelUpdater Init(GrenadeModel server, GrenadeClientModel client, IReadOnlyDictionary<int, BattleCharacterEntityView> characterViews, GrenadeViewDescriptions grenadeViewDescriptions, ICharacterSlotsModel characterSlotsModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private Vector3 GetNotParallelAuxiliaryVector([In][IsReadOnly] ref Vector3 original)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		private Vector3 GetRandomOrthogonalVector([In][IsReadOnly] ref Vector3 source)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		void IUpdater.Update()
		{
		}
	}
}
