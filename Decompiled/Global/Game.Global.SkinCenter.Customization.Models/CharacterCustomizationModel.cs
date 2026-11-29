using System.Runtime.CompilerServices;
using Models.References.Cop;
using UnityEngine;

namespace Game.Global.SkinCenter.Customization.Models;

public class CharacterCustomizationModel
{
	public bool IsBagVisible { get; set; }

	public bool IsBagStrapVisible { get; set; }

	public bool IsMaskVisible { get; set; }

	public bool IsCopEquipVisible { get; set; }

	public bool IsPrisonerEquipVisible { get; set; }

	public bool IsNaked { get; set; }

	public bool ForceBald { get; set; }

	public bool IsDetailCustomization { get; set; }

	public bool IsTattooAnimationVisible { get; set; }

	public int TattooGrade { get; set; }

	public float ConstrictionProgress { get; set; }

	public Vector3 ConstrictionPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector3 ConstrictionNormal
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public CopCustomizeDescription CopCustomizeDescription { get; set; }
}
