using System.Collections.Generic;
using Game.Battle.PhysicsDebug.View.BattleCharacter;
using Game.Battle.PhysicsDebug.View.Car;
using Game.Battle.PhysicsDebug.View.Helicopter;
using Game.Battle.PhysicsDebug.View.Kinematic;
using Models.Models.PhysicsDebug.Data;
using UnityEngine;

namespace Game.Battle.PhysicsDebug.Model
{
	public class PhysicsDebugModel
	{
		public bool IsEnabled;

		public bool IsDebugMode;

		public Color32 ServerColor;

		public Color32 ClientColor;

		public Color32 ViewColor;

		public Material ServerMaterial;

		public Material ClientMaterial;

		public Material ViewMaterial;

		public int RecordIndex;

		public int RecordSubIndex;

		public readonly List<GameObject> HiddenGameObjectsForDebugMode;

		public readonly List<PhysicsDebugTickData> ServerTimeline;

		public readonly List<PhysicsDebugTickData> ClientTimeline;

		public readonly List<PhysicsDebugTickData> ViewTimeline;

		public readonly Dictionary<int, PhysicsDebugCarView> SpawnedServerCars;

		public readonly Dictionary<int, PhysicsDebugCarView> SpawnedClientCars;

		public readonly Dictionary<int, PhysicsDebugCarView> SpawnedViewCars;

		public readonly Dictionary<int, PhysicsDebugHelicopterView> SpawnedServerHelicopters;

		public readonly Dictionary<int, PhysicsDebugHelicopterView> SpawnedClientHelicopters;

		public readonly Dictionary<int, PhysicsDebugHelicopterView> SpawnedViewHelicopters;

		public readonly Dictionary<int, PhysicsDebugBattleCharacterView> SpawnedServerBattleCharacters;

		public readonly Dictionary<int, PhysicsDebugBattleCharacterView> SpawnedClientBattleCharacters;

		public readonly Dictionary<int, PhysicsDebugBattleCharacterView> SpawnedViewBattleCharacters;

		public readonly Dictionary<int, PhysicsDebugKinematicObjectsControllerView> SpawnedServerKinematicObjectsControllers;

		public readonly Dictionary<int, PhysicsDebugKinematicObjectsControllerView> SpawnedClientKinematicObjectsControllers;

		public readonly Dictionary<int, PhysicsDebugKinematicObjectsControllerView> SpawnedViewKinematicObjectsControllers;
	}
}
