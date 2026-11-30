using Game.Battle.Entities.Helicopter.Views;
using UnityEngine;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterDecorativeHelicopterView : MonoBehaviour
	{
		[field: SerializeField]
		public HelicopterMaterialView HelicopterMaterialView { get; private set; }
	}
}
