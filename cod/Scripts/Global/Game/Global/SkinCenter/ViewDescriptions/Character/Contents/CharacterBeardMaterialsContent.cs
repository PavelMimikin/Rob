using Kefir.InspectorAttributes;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character.Contents
{
	[CreateAssetMenu(fileName = "CharacterBeardMaterialsContent", menuName = "ScriptableObjects/ViewDescription/Customizer/Contents/BeardMaterials")]
	public class CharacterBeardMaterialsContent : ScriptableObject
	{
		[TooltipIcon("Материалы бороды", null)]
		public Material[] Materials;

		[TooltipIcon("Материал щетины, если не задано, то щетина не рисуется", null)]
		public Material BristleMaterial;
	}
}
