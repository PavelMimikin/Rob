using Framework.Core.Identified;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Game.Global.UI.SkinCenter;
using UnityEngine;

namespace Game.Global.SkinCenter.Context
{
	public class SkinCenterCellWithColorContext<TDescription, TViewDescription> : ISkinCenterColorContext, ISkinCenterSelectableContext where TDescription : IIdentified where TViewDescription : ISkinCenterCellViewDescription, ISkinCenterSkinCellWithColorViewDescription
	{
		private readonly ITemporaryIdentified _colorModel;

		private readonly ITemporaryIdentified _cellWithColorModel;

		private readonly string _id;

		private readonly SkinCenterCellViewDescriptions<TDescription, TViewDescription> _cellsWithColorsViewDescription;

		public Color Color
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public bool Selected
		{
			get
			{
				return false;
			}
		}

		public bool Confirmed
		{
			get
			{
				return false;
			}
		}

		public bool IsClicked { get; set; }

		public SkinCenterCellWithColorContext(ITemporaryIdentified colorModel, ITemporaryIdentified cellWithColorModel, string id, SkinCenterCellViewDescriptions<TDescription, TViewDescription> cellsWithColorsViewDescription)
		{
		}

		public void OnSelect()
		{
		}
	}
}
