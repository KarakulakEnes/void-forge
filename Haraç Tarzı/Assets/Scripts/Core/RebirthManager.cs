using UnityEngine;

namespace IdleGame.Core
{
    /// <summary>
    /// Eski sahneler için: PlayerLevelManager yoksa ekler ve kendini kaldırır.
    /// </summary>
    public class RebirthManager : MonoBehaviour
    {
        void Awake()
        {
            if (PlayerLevelManager.Instance == null)
                gameObject.AddComponent<PlayerLevelManager>();

            Destroy(this);
        }
    }
}
