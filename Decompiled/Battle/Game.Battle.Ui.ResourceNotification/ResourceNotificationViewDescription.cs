using UnityEngine;

namespace Game.Battle.Ui.ResourceNotification;

[CreateAssetMenu(fileName = "ResourceNotificationViewDescription", menuName = "ScriptableObjects/ViewDescription/ResourceNotificationViewDescription", order = 1)]
public class ResourceNotificationViewDescription : ScriptableObject
{
	[field: SerializeField]
	public int MaxCount { get; private set; }

	[field: SerializeField]
	public float ItemHeight { get; private set; }

	[field: SerializeField]
	public long LifeTime { get; private set; }

	[field: SerializeField]
	public long SpawnMessageDelay { get; private set; }

	public float BottomPoint => 0f;

	public float MoveSpeed => 0f;

	public float GetSlotY(float topY, int index)
	{
		return 0f;
	}
}
