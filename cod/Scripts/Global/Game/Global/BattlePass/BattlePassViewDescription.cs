using System;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Kefir.InspectorAttributes;
using Models.References.BattlePass;
using UI;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Global.BattlePass
{
	[Serializable]
	public class BattlePassViewDescription : IIdentified, ISerializationCallbackReceiver
	{
		[SerializeField]
		[TooltipIcon("Картинка сезона на баннере в хорошем качестве", null)]
		private AssetReferenceSprite _artSprite;

		[SerializeField]
		[TooltipIcon("Сцена сезона: префаб с камерой, встаёт в сцену скинцентра на вкладке «Сезон»; пусто — у сезона нет сцены", null)]
		private AssetReference _sceneContent;

		[field: SerializeField]
		public IdentifiedProperty<BattlePassDescription> Identified { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Заголовок сезона на баннере и экране наград", null)]
		public Text Title { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Описание сезона на баннере", null)]
		public Text Description { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Размывать сцену сезона под баннером: включает блюр в состоянии фона баннера", null)]
		public bool IsBlurBackground { get; private set; }

		public ILoadedContent<Sprite> ArtSprite { get; private set; }

		public LoadedComponentContent<Transform> Scene { get; private set; }

		public ILoadedContent[] Content { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
