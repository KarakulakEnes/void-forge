using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class ChestDisplayUI : MonoBehaviour
    {
        public const string DefaultResourcesPath = "ChestOpenSprites";

        [SerializeField] Image chestImage;
        [SerializeField] ChestOpenSpriteSet spriteSet;
        [SerializeField] bool blockInteractionWhilePlaying = true;

        Coroutine playRoutine;

        public bool IsPlaying => playRoutine != null;
        public bool BlocksInteraction => blockInteractionWhilePlaying && IsPlaying;

        void Awake()
        {
            if (chestImage == null)
                chestImage = GetComponent<Image>();

            if (spriteSet == null)
                spriteSet = Resources.Load<ChestOpenSpriteSet>(DefaultResourcesPath);

            ShowIdle();
        }

        void OnDisable()
        {
            if (playRoutine != null)
            {
                StopCoroutine(playRoutine);
                playRoutine = null;
            }
        }

        public void Configure(Image image, ChestOpenSpriteSet set)
        {
            if (image != null)
                chestImage = image;
            if (set != null)
                spriteSet = set;

            ShowIdle();
        }

        public void ShowIdle()
        {
            if (chestImage == null || spriteSet == null)
                return;

            var idle = spriteSet.GetIdleSprite();
            if (idle != null)
            {
                chestImage.sprite = idle;
                chestImage.color = Color.white;
                chestImage.preserveAspect = true;
                chestImage.enabled = true;
            }
        }

        public void ShowHoldFrame()
        {
            if (chestImage == null || spriteSet == null)
                return;

            var hold = spriteSet.GetHoldSprite();
            if (hold != null)
                chestImage.sprite = hold;
        }

        public void PlayOpen(Action onComplete = null)
        {
            if (spriteSet == null || spriteSet.frames == null || spriteSet.frames.Length == 0)
            {
                onComplete?.Invoke();
                return;
            }

            if (playRoutine != null)
                StopCoroutine(playRoutine);

            playRoutine = StartCoroutine(PlayOpenRoutine(onComplete));
        }

        IEnumerator PlayOpenRoutine(Action onComplete)
        {
            if (chestImage != null)
                chestImage.enabled = true;

            var duration = Mathf.Max(0.01f, spriteSet.frameDuration);

            for (var i = 0; i < spriteSet.frames.Length; i++)
            {
                var frame = spriteSet.frames[i];
                if (frame != null && chestImage != null)
                    chestImage.sprite = frame;

                yield return new WaitForSecondsRealtime(duration);
            }

            ShowHoldFrame();
            playRoutine = null;
            onComplete?.Invoke();
        }
    }
}
