using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Car;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.ViewDescriptions
{
	public class CarSkinViewDescriptions : SkinCenterCellViewDescriptions<CarDescription, CarSkinViewDescription>
	{
		[field: SerializeField]
		public LocalizedString DefaultCarName { get; private set; }
	}
}
