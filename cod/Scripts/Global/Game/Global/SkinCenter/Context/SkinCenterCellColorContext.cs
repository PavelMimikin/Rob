using Game.Global.SkinCenter.ViewDescriptions.Base;
using Game.Global.UI.SkinCenter;
using UnityEngine;

namespace Game.Global.SkinCenter.Context
{
	public class SkinCenterCellColorContext : ISkinCenterColorContext, ISkinCenterSelectableContext
	{
		private readonly ITemporaryIdentified _model;

		private readonly string _id;

		private readonly ISkinCenterCellColorViewDescription _colorViewDescription;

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

		public SkinCenterCellColorContext(ITemporaryIdentified model, string id, ISkinCenterCellColorViewDescription colorViewDescription)
		{
		}

		public void OnSelect()
		{
		}
	}
}
