using System.Collections.Generic;
using Game.Global.Settings;
using Game.Rendering.UIBlur;
using Game.Shared.Models.Screens;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Global.UI
{
	public class UiCameraCanvasView : MonoBehaviour
	{
		[Tooltip("Счетчик, выдающий количество компонентов UIBlurReceiver внутри себя. Нужен для включения блюра")]
		[SerializeField]
		private UIBlurReceiverCounterContainer _counterContainerToStartRenderWithBlur;

		private Camera[] _baseCameras;

		private InBattleSettingsModel _inBattleSettingsModel;

		private List<IScreenModel> _nonBlurrableScreens;

		[field: Tooltip("Камера, необходимая для рендера Canvas в отдельном URP, чтобы потом сделать блюр вместе с содержимым UiCanvas")]
		[field: SerializeField]
		public Camera UiCamera { get; private set; }

		[field: Tooltip("Canvas, который при RenderMode.ScreenSpaceCamera дополнительно будет блюриться")]
		[field: SerializeField]
		public Canvas UiCanvas { get; private set; }

		[field: Tooltip("NoScaleCanvas, который должен менять свой RenderMode совместно с UiCanvas. Это нужно для того, чтобы он не рисовался поверх")]
		[field: SerializeField]
		public Canvas NoScaleCanvas { get; private set; }

		public RenderMode CurrentRenderMode
		{
			get
			{
				return (RenderMode)0;
			}
		}

		public void SetRenderType(CameraRenderType renderType)
		{
		}

		public void Initialize(InBattleSettingsModel inBattleSettingsModel, Camera[] baseCameras, List<IScreenModel> nonBlurrableScreens)
		{
		}

		private void LateUpdate()
		{
		}

		private void RemoveUiCameraFromStackEnableTAA()
		{
		}

		private void AddUiCameraToStackDisableTAA()
		{
		}
	}
}
