using UnityEngine;

namespace Game.Realm.Sectors
{
	public class RealmPopulationView : MonoBehaviour
	{
		[SerializeField]
		private MeshRenderer[] _population;

		private int _wasPopulationAmount;

		private Material _defaultUser;

		private Material _firstUser;

		public void SetPopulation(int populationAmount, Material defaultUser, Material firstUser)
		{
		}
	}
}
