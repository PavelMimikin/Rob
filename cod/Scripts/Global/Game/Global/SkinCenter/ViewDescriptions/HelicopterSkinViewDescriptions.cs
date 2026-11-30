using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Helicopter;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.ViewDescriptions
{
	[CreateAssetMenu(fileName = "HelicopterSkinViewDescriptions", menuName = "ScriptableObjects/ViewDescription/Customizer/HelicopterSkinViewDescriptions")]
	public class HelicopterSkinViewDescriptions : SkinCenterCellViewDescriptions<HelicopterDescription, HelicopterSkinViewDescription>
	{
		[field: SerializeField]
		public LocalizedString DefaultHelicopterName { get; private set; }
	}
}
