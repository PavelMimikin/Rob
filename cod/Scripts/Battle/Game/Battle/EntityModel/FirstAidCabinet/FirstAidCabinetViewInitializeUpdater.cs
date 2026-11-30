using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Content.Disposable;
using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Collections;
using Game.Global;
using Game.Targets;
using Models.Models.FirstAidCabinet;
using Models.Models.Plot;
using Models.Models.PrimitiveModel;
using Models.Models.PublicId;
using Models.References.FirstAidCabinet;
using Models.References.Location;
using UnityEngine;
using Utils.RenderersCullingSystem;

namespace Game.Battle.EntityModel.FirstAidCabinet
{
	public class FirstAidCabinetViewInitializeUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly ITargetSubsystem _targetSubsystem;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly FirstAidCabinetSlotDescription _slotDescription;

		private readonly FirstAidCabinetModel _firstAidCabinetModel;

		private readonly int _entityId;

		private readonly IPrimitiveModel<FirstAidCabinetDescription> _descriptionModel;

		[TupleElementNames(new string[] { "Point", "IsBuiltIn" })]
		private readonly IReadOnlyDictionary<FirstAidCabinetSlotDescription, ValueTuple<OrientedPoint, bool>> _firstAidCabinetPoints;

		private readonly PublicIdModel _publicIdModel;

		private readonly PlotModel _plotModel;

		private readonly Transform _parent;

		private readonly ReadOnly.Dictionary<int, RenderersCullingRoomModel> _buildingRooms;

		private readonly int _roomId;

		private readonly UpdaterPool _updaterPool;

		private IDisposableContent<FirstAidCabinetView> _content;

		private IRegisterDisposable _disposable;

		private FirstAidCabinetViewUpdater _updater;

		private IStoppedUpdater _roomUpdater;

		private IUpdater _markerUpdater;

		private bool _needFirstLookMarker;

		private FirstAidCabinetDescription _description;

		public FirstAidCabinetViewInitializeUpdater(GlobalModel globalModel, BattleModel battleModel, PlotModel plotModel, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, FirstAidCabinetSlotDescription slotDescription, FirstAidCabinetModel firstAidCabinetModel, int entityId, IPrimitiveModel<FirstAidCabinetDescription> descriptionModel, [TupleElementNames(new string[] { "Point", "IsBuiltIn" })] IReadOnlyDictionary<FirstAidCabinetSlotDescription, ValueTuple<OrientedPoint, bool>> firstAidCabinetPoints, ReadOnly.Dictionary<int, RenderersCullingRoomModel> buildingRooms, int roomId, UpdaterPool updaterPool, Transform parent, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void Dispose()
		{
		}
	}
}
