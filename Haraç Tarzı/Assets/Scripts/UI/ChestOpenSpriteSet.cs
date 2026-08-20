using UnityEngine;

namespace IdleGame.UI
{
    [CreateAssetMenu(fileName = "ChestOpenSpriteSet", menuName = "Idle Game/Chest Open Sprite Set")]
    public class ChestOpenSpriteSet : ScriptableObject
    {
        [Tooltip("Kapalı sandık + açılış kareleri sırayla (ör. 12 kare).")]
        public Sprite[] frames;

        [Tooltip("Bekleme görünümü — genelde 0 (ilk kare).")]
        public int idleFrameIndex;

        [Tooltip("Animasyon sonunda kalınacak kare — -1 = son kare.")]
        public int holdFrameIndex = -1;

        [Tooltip("Kare başına süre (saniye). 12 kare × 0.06 ≈ 0.7 sn")]
        public float frameDuration = 0.06f;

        public Sprite GetIdleSprite()
        {
            if (frames == null || frames.Length == 0)
                return null;

            var index = Mathf.Clamp(idleFrameIndex, 0, frames.Length - 1);
            return frames[index];
        }

        public Sprite GetHoldSprite()
        {
            if (frames == null || frames.Length == 0)
                return null;

            var index = holdFrameIndex < 0 ? frames.Length - 1 : Mathf.Clamp(holdFrameIndex, 0, frames.Length - 1);
            return frames[index];
        }
    }
}
