using System;
using System.Collections.Generic;
using AK.Wwise;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Game.Battle.EntityModel.Helicopter.Views;
using Models.References.Helicopter;
using Models.References.Vehicle.Seat;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle.EntityModel.Helicopter
{
	[Serializable]
	public class HelicopterViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
	{
		[SerializeField]
		private AssetReference _prefab;

		[SerializeField]
		[Tooltip("Посадочные места, где нет двери для анимации персонажа при посадке")]
		private IdentifiedProperty<VehicleSeatSlotDescription>[] _noDoorsSeats;

		private HashSet<string> _noDoorsSeatsIds;

		[field: SerializeField]
		public IdentifiedProperty<HelicopterDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public Switch HelicopterType { get; private set; }

		public LoadedComponentContent<HelicopterEntityView> EntityView { get; private set; }

		[field: SerializeField]
		public AnimationCurve EngineSpeedCurve { get; private set; }

		[field: SerializeField]
		public float MainRotorMaxRotationSpeed { get; private set; }

		[field: SerializeField]
		public float SecondaryRotorMaxRotationSpeed { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float CharacteristicSpeed { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float CharacteristicHandling { get; private set; }

		[field: SerializeField]
		[field: Tooltip("Погрешность хода подвески для определения состояния - находится ли колесо (у вертолета тоже колеса внутри игровой логики, просто рисуются как шасси) на лимите сжатия или нет. Чем ближе значение к 0, тем меньше диапазон, который можно воспринимать как лимит подвески. Пример: rest позиция хода = 0.3, ход подвески вверх по справочнику = 0.1, т.е. реальный лимит подвески будет на длине 0.2, но из-за погрешностей вычислений и в целом погрешностей игровых ситуаций может так получится, что длина будет равна 0.2001 и это не будет считаться лимитом. Для этого и нужно это значение, чтобы сгладить такие вещи.")]
		public float SuspensionLimitCollisionThreshold { get; private set; }

		[field: SerializeField]
		public Sprite Sprite { get; private set; }

		public ILoadedContent[] Content { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		public bool NeedCharacterDoorAnim(VehicleSeatSlotDescription seat)
		{
			return false;
		}
	}
}
