using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.BreakableCollider;
using Models.Models.BreakableColliderBreakEvents;
using Models.Models.BreakableColliderHits;
using Models.Models.BreakableColliderSetBodies;
using Models.Models.BreakableColliderSetDestroy;
using Models.Models.BreakableColliderSetInitialize;
using Models.Models.ShotEvents;
using Models.References.BreakableCollider;

namespace Models.Models.BreakableColliderSet
{
	public class BreakableColliderSetModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreakableColliderSetDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreakableColliderSetInitializeModel _003CInitialize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreakableColliderSetDestroyModel _003CDestroy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreakableColliderSetBodiesModel _003CBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ShotEventsModel _003CShotEvents_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreakableColliderBreakEventsModel _003CBreakEvents_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<BreakableColliderModel> _003CBreakableColliderModels_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreakableColliderHitsModel<LocationBreakableColliderDescription> _003CHits_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public BreakableColliderSetDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public BreakableColliderSetInitializeModel Initialize
		{
			[CompilerGenerated]
			get
			{
				return _003CInitialize_003Ek__BackingField;
			}
		}

		public BreakableColliderSetDestroyModel Destroy
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroy_003Ek__BackingField;
			}
		}

		public BreakableColliderSetBodiesModel Bodies
		{
			[CompilerGenerated]
			get
			{
				return _003CBodies_003Ek__BackingField;
			}
		}

		public ShotEventsModel ShotEvents
		{
			[CompilerGenerated]
			get
			{
				return _003CShotEvents_003Ek__BackingField;
			}
		}

		public BreakableColliderBreakEventsModel BreakEvents
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakEvents_003Ek__BackingField;
			}
		}

		public IReadOnlyList<BreakableColliderModel> BreakableColliderModels
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakableColliderModels_003Ek__BackingField;
			}
		}

		public BreakableColliderHitsModel<LocationBreakableColliderDescription> Hits
		{
			[CompilerGenerated]
			get
			{
				return _003CHits_003Ek__BackingField;
			}
		}

		public BreakableColliderSetModel(int id, BreakableColliderSetData data)
		{
		}
	}
}
