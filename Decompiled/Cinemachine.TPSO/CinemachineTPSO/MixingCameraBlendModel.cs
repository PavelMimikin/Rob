using Cinemachine;

namespace CinemachineTPSO;

public class MixingCameraBlendModel
{
	public (CinemachineVirtualCameraBase camera, bool needBlend) ActiveCamera { get; set; }

	public bool IsBlending { get; set; }
}
