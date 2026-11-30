using Content.ContentWrappers;
using Core;
using Game.Battle.Afak;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle.Equipment.UsableItem
{
	public class UsableItemViewDescriptions : ViewDescriptions<UsableItemDescription, UsableItemViewDescription>
	{
		[SerializeField]
		private AssetReference _afakSuppliesView;

		[field: SerializeField]
		public Vector3 LocalAfakSyringePosition { get; private set; }

		[field: SerializeField]
		public Vector3 LocalAfakSyringeRotation { get; private set; }

		[field: SerializeField]
		public Vector3 LocalAfakStaplerPosition { get; private set; }

		[field: SerializeField]
		public Vector3 LocalAfakStaplerRotation { get; private set; }

		[field: SerializeField]
		public Vector3 LocalAfakBandagePosition { get; private set; }

		[field: SerializeField]
		public Vector3 LocalAfakBandageRotation { get; private set; }

		[field: SerializeField]
		public Vector2 SyringeRange { get; private set; }

		[field: SerializeField]
		public Vector2 StaplerRange { get; private set; }

		[field: SerializeField]
		public Vector2 BandageRange { get; private set; }

		public LoadedComponentContent<AfakSuppliesView> AfakSuppliesView { get; private set; }

		public Quaternion AfakSyringeLocalRotation { get; private set; }

		public Quaternion AfakStaplerLocalRotation { get; private set; }

		public Quaternion AfakBandageLocalRotation { get; private set; }

		protected override void AfterDeserialize()
		{
		}
	}
}
