using UnityEngine.Events;

namespace UnityEngine.Localization.Components
{
	public class LocalizedAssetEvent<TObject, TReference, TEvent> : LocalizedAssetBehaviour<TObject, TReference> where TObject : Object where TReference : LocalizedAsset<TObject>, new() where TEvent : UnityEvent<TObject>, new()
	{
		[SerializeField]
		private TEvent m_UpdateAsset;

		public TEvent OnUpdateAsset
		{
			get
			{
				return default(TEvent);
			}
			set
			{
			}
		}

		protected override void UpdateAsset(TObject localizedAsset)
		{
		}
	}
}
