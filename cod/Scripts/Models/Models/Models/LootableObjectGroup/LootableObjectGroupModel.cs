using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.Models.LootObjectModel.Random;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.References.LootableObjectGroup;
using Models.Utils.Data.Colliders;
using Models.Utils.Pool;

namespace Models.Models.LootableObjectGroup
{
	public class LootableObjectGroupModel
	{
		private static readonly Pool<CollidersIdData> _collidersIdDataPool;

		private readonly List<CollidersIdData> _randomLootCollidersIdData;

		[CompilerGenerated]
		private readonly LocationLootableObjectGroupDescription _003CDescription_003Ek__BackingField;

		public LocationLootableObjectGroupDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public LootableObjectGroupModel(LocationLootableObjectGroupDescription description)
		{
		}

		public void InitializeRandomLootObjects(ReadOnly.Dictionary<int, RandomLootObjectModel> randomLootObjects, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		public void DestroyRandomLootObjects(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}
	}
}
