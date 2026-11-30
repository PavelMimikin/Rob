using Core;
using Models.References.Battle;
using UnityEngine;

namespace Game.Battle.Role
{
	public class CharacterRoleViewDescriptions : ViewDescriptions<PlayerRoleDescription, CharacterRoleViewDescription>
	{
		[SerializeField]
		[Tooltip("Дистанции, на которых никнейм появляется и скрывается в метрах")]
		private DistanceRange _characterNicknameVisibleRange;

		[SerializeField]
		[Tooltip("Дистанции, на которых персонаж в транспорте появляется и скрывается в метрах")]
		private DistanceRange _characterInVehicleNicknameVisibleRange;

		[SerializeField]
		[Tooltip("Дистанции, на которых над головой соклана появляется и скрывается индикатор в мирных локациях (поселение/сектор-центр/хаб) в метрах")]
		private DistanceRange _clanMemberIndicatorVisibleRange;

		[field: SerializeField]
		[field: Tooltip("Дистанция (по плоскости XZ), в пределах которой машины копов отображаются на карте (метры)")]
		public float CopCarsAtMapVisibilityDistanceXZ { get; private set; }

		[field: SerializeField]
		[field: Tooltip("Приоритет отрисовки машин копов на радаре (чем выше — тем поверх остальных маркеров)")]
		public float RadarShowingCopCarsPriority { get; private set; }

		public float CopCarsAtMapVisibilityDistanceXZSqr { get; private set; }

		public float RadarShowingCopCarsXyScale { get; private set; }

		public DistanceRange CharacterNicknameVisibleSqrRange { get; private set; }

		public DistanceRange CharacterInVehicleNicknameVisibleSqrRange { get; private set; }

		public DistanceRange ClanMemberIndicatorVisibleSqrRange { get; private set; }

		protected override void AfterDeserialize()
		{
		}
	}
}
