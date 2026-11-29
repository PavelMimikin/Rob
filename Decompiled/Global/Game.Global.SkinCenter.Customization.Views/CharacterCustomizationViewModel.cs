using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Global.SkinCenter.Customization.Views;

public class CharacterCustomizationViewModel
{
	private Mesh[] _beardMeshLods;

	private Mesh[] _bodyMeshLods;

	private Mesh[] _strapMeshLods;

	private Mesh[] _hairMeshLods;

	private Mesh[] _headMeshLods;

	private Mesh[] _browsMeshLods;

	private Mesh[] _eyelashesMeshLods;

	private Mesh[] _baldMeshLods;

	private Mesh[] _bristleMeshLods;

	private Mesh[] _bagMeshLods;

	private Mesh[] _maskMeshLods;

	public Material BaldMaterial { get; private set; }

	public Material BristleMaterial { get; private set; }

	public Material[] BeardMaterials { get; private set; }

	public Material[] BodyMaterials { get; private set; }

	public Material[] HairMaterials { get; private set; }

	public Material HeadMaterial { get; private set; }

	public Material BrowsMaterial { get; private set; }

	public Material BagMaterial { get; private set; }

	public Material StrapMaterial { get; private set; }

	public Material[] MaskMaterials { get; private set; }

	public Texture2D MakeupTexture { get; private set; }

	public Texture2D MarkTexture { get; private set; }

	public Texture2D MarkNormalMap { get; private set; }

	public Texture2D MarkMaskMap { get; private set; }

	public Material[] KeychainMaterials { get; private set; }

	public Material KeychainChainMaterial { get; private set; }

	public Mesh[] KeychainMeshes { get; private set; }

	public Mesh[] KeychainRingMeshes { get; private set; }

	public Mesh[] KeychainChainMeshes { get; private set; }

	public Texture2D TattooTexture { get; private set; }

	public int TattooGrade { get; private set; }

	public bool HasHair => false;

	public bool HasBald => false;

	public bool HasBeard => false;

	public bool HasBristle => false;

	public Vector3 EyesBoneLeft
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector3 EyesBoneRight
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector3 EyelidPositionOffset
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector3 BodyBagPositionOffset
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector3 BagPositionOffset
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector3 BagEulerAngles
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector3 KeychainPositionOffset
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector3 MaskPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector3 MaskScale
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public int StrapBoneId { get; private set; }

	public void SetBeard(Material[] beardMaterials, Mesh[] beardMeshLods)
	{
	}

	public void SetBristle(Material bristleMaterial)
	{
	}

	public void SetNoBeard()
	{
	}

	public void SetBody(Material[] bodyMaterials, Mesh[] bodyMeshLods)
	{
	}

	public void SetHair(Material[] hairMaterials, Material baldMaterial, Mesh[] hairMeshLods)
	{
	}

	public void SetHead(Material headMaterial, Material browsMaterial, Vector3 eyesBoneLeft, Vector3 eyesBoneRight, Vector3 eyelidPositionOffset, Mesh[] headMeshLods, Mesh[] browsMeshLods, Mesh[] eyelashesMeshLods, Mesh[] baldMeshLods, Mesh[] bristleMeshLods)
	{
	}

	public void SetBag(Material bagMaterial, Mesh[] bagMeshLods, Vector3 bodyBagPositionOffset, Vector3 bagPositionOffset, Vector3 bagEulerAngles, Vector3 bagKeychainPositionOffset)
	{
	}

	public void SetNoBag()
	{
	}

	public void SetBagStrap(Material strapMaterial, Mesh[] strapMeshLods, int strapBoneId)
	{
	}

	public void SetNoBagStrap()
	{
	}

	public void SetMask(Material[] maskMaterials, Mesh[] maskMeshLods, Vector3 localPosition, Vector3 localScale)
	{
	}

	public void SetNoMask()
	{
	}

	public void SetMakeup(Texture2D makeupTexture)
	{
	}

	public void SetMark(Texture2D markTexture, Texture2D markNormalMap, Texture2D markMaskMap)
	{
	}

	public void SetKeychain(Material[] keychainMaterials, Material keychainChainMaterial, Mesh[] keychainMeshes, Mesh[] keychainRings, Mesh[] keychainChains)
	{
	}

	public void SetNoKeychain()
	{
	}

	public void SetTattoo(Texture2D tattooTexture, int tattooGrade)
	{
	}

	public Mesh GetBeardMeshLod(int index)
	{
		return null;
	}

	public Mesh GetBodyMeshLod(int index)
	{
		return null;
	}

	public Mesh GetStrapMeshLod(int index)
	{
		return null;
	}

	public Mesh GetHairMeshLod(int index)
	{
		return null;
	}

	public Mesh GetHeadMeshLod(int index)
	{
		return null;
	}

	public Mesh GetBrowsMeshLod(int index)
	{
		return null;
	}

	public Mesh GetEyelashesMeshLod(int index)
	{
		return null;
	}

	public Mesh GetBaldMeshLod(int index)
	{
		return null;
	}

	public Mesh GetBristleMeshLod(int index)
	{
		return null;
	}

	public Mesh GetBagMeshLod(int index)
	{
		return null;
	}

	public Mesh GetMaskMeshLod(int index)
	{
		return null;
	}
}
