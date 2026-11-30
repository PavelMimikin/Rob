using System;
using System.Collections.Generic;
using Models.Models.PhysicsScene;
using Models.Physics.PhysicsBodies;
using UnityEngine;
using UnityEngine.Serialization;

namespace Utils.PhysicsSceneDebugRenderer
{
	public class PhysicsSceneDebugRendererComponent : MonoBehaviour
	{
		[Serializable]
		public struct PhysicsSceneDebugRendererSurfaceColorData
		{
			public byte SurfaceType;

			public Color Color;
		}

		private readonly IPhysicsSceneDebugRenderer _physicsSceneDebugRenderer;

		private PhysicsSceneModel _scene;

		private Func<PhysicsBodyId> _getPointOfViewBodyId;

		[Space]
		public bool Enable;

		public PhysicsSceneDebugColorMode DebugColorMode;

		[Space]
		[Space]
		[Header("COMMON SETTINGS")]
		[Space]
		[Tooltip("WARNING: чем больше значение, тем больше коллайдеров захватывает отрисовка и тем больше времени потратится на эту отрисовку. FPS может очень быстро упасть. Оптимальное значение около 30")]
		public float DrawRadius;

		[Space]
		[Tooltip("отрисовывать AABB тел вместо их коллайдеров (ограничивающий прямоугольник параллельный осям координат)")]
		public bool DrawOnlyAABB;

		[Tooltip("отрисовывать коллайдеры как есть, но с отладкой состояния сна, которая в виде цвета коллайдера покажет спит он или бодрствует (эта опция может перекрывать какие-то другие опции)")]
		public bool DrawOnlySleepState;

		[Space]
		[Tooltip("true == рисовать тела с Enabled=false; false == не рисовать тела с Enabled=false")]
		public bool DrawDisabled;

		[FormerlySerializedAs("DrawStaticBodyType")]
		[Space]
		[Space]
		[Header("TYPE SETTINGS")]
		[Space]
		[Tooltip("отрисовка запекаемой статичной геометрии, которая генерируется через редактор")]
		public bool DrawBakedBodyType;

		[Tooltip("отрисовка статичной геометрии, которая создается в рантайме")]
		public bool DrawStaticType;

		[Tooltip("отрисовка коллайдеров игроков")]
		public bool DrawPlayerType;

		[Tooltip("отрисовка коллайдеров динамических тел; скорее всего это будет только транспорт")]
		public bool DrawDynamicType;

		[Tooltip("отрисовка кинематики; выдвижные двери, открывающиеся по кнопки гаражные двери, столбики")]
		public bool DrawKinematicType;

		[Tooltip("отрисовка возможности простреливания коллайдера; работает со статикой, если та включена. перекрывает текущее цветовыделение других коллайдеров")]
		public bool DrawDisabledShotsType;

		[Tooltip("отрисовка возможности пролета гранаты через коллайдер; работает со статикой, если та включена. перекрывает текущее цветовыделение других коллайдеров; если включено несколько подобных опций, то отдается приоритет тем, что выше (DrawDisabledShotsType)")]
		public bool DrawDisabledGrenadeCollisionsType;

		[Space]
		[Space]
		[Header("TERRAIN SETTINGS")]
		[Space]
		[Tooltip("цвета для различных типов поверхности на террейне; если тут указать цвета для определенных SurfaceType, то они будут подсвечиваться при отрисовке террейна")]
		public PhysicsSceneDebugRendererSurfaceColorData[] TerrainSurfaceTypesColorsArray;

		private readonly Dictionary<byte, Color> _terrainSurfaceTypesColors;

		[Space]
		[Tooltip("альфа, котороая будет выставлена для всех отметок SurfaceType на террейне")]
		public float TerrainSurfaceTypeColorAlpha;

		[HideInInspector]
		[Range(0f, 1f)]
		public float TerrainSurfaceFillAlpha;

		public void Init(PhysicsSceneModel scene, Func<PhysicsBodyId> getPointOfViewBodyId)
		{
		}
	}
}
