using System;
using UnityEngine;
using UnityEngine.UI;
using Ward13.AI;
using Ward13.Horror;

namespace Ward13.Level2
{
    /// <summary>
    /// How many hits the player survives. Every hit puts more blood on the screen; it fades again when he stays
    /// out of trouble for a while. The last hit kills him (CheckpointRespawn takes over).
    /// </summary>
    public class PlayerHealth : MonoBehaviour
    {
        public static PlayerHealth Instance { get; private set; }
        public static event Action Hurt;                 // hit, but still alive
        public static event Action<EnemyAI> Died;

        public int maxHits = 3;
        public float healDelay = 12f;                    // seconds without a hit before one hit heals
        public Sprite bloodScreen;
        public Material bloodPool;                       // left on the floor where he was hit

        public int Hits { get; private set; }

        Image blood, flash;
        float bloodAlpha, healTimer;

        void Awake()
        {
            Instance = this;
            var canvas = new GameObject("UI_Blood", typeof(Canvas)).GetComponent<Canvas>();
            canvas.transform.SetParent(transform, false);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 10;
            blood = FullScreen(canvas.transform, bloodScreen);
            flash = FullScreen(canvas.transform, null);
        }

        static Image FullScreen(Transform parent, Sprite sprite)
        {
            var image = new GameObject("Image", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            image.transform.SetParent(parent, false);
            image.rectTransform.anchorMin = Vector2.zero; image.rectTransform.anchorMax = Vector2.one;
            image.rectTransform.offsetMin = image.rectTransform.offsetMax = Vector2.zero;
            image.sprite = sprite; image.raycastTarget = false; image.color = Color.clear;
            return image;
        }

        public void Hit(EnemyAI enemy)
        {
            if (Hits >= maxHits) return;
            Hits++;
            healTimer = healDelay;
            flash.color = new Color(0.03f, 0.005f, 0.005f, 0.55f);    // the view goes dark for a moment, no red flash
            CameraShake.AddTrauma(0.9f);
            LeaveBlood();
            if (Hits >= maxHits) Died?.Invoke(enemy); else Hurt?.Invoke();
        }

        public void HealFully() { Hits = 0; bloodAlpha = 0f; }

        void Update()
        {
            if (Hits > 0 && Hits < maxHits && (healTimer -= Time.deltaTime) <= 0f) { Hits--; healTimer = healDelay * 0.5f; }

            float wanted = Hits == 0 ? 0f : Mathf.Lerp(0.5f, 0.9f, (Hits - 1f) / (maxHits - 1f));
            bloodAlpha = Mathf.MoveTowards(bloodAlpha, wanted, Time.unscaledDeltaTime * (wanted > bloodAlpha ? 1.6f : 0.2f));
            float pulse = Hits > 0 ? 0.04f * Mathf.Sin(Time.time * (1.2f + Hits * 0.7f)) : 0f;    // a slow pulse, a little faster when badly hurt
            blood.color = new Color(1f, 1f, 1f, Mathf.Clamp01(bloodAlpha + pulse * bloodAlpha));
            flash.color = new Color(0.03f, 0.005f, 0.005f, Mathf.MoveTowards(flash.color.a, 0f, Time.unscaledDeltaTime * 1.2f));
        }

        void LeaveBlood()
        {
            GameObject pool = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(pool.GetComponent<Collider>());
            pool.name = "Blood";
            Vector3 p = PlayerStealth.Current.transform.position; p.y = 0.018f + Hits * 0.001f;
            pool.transform.SetPositionAndRotation(p, Quaternion.Euler(90f, UnityEngine.Random.Range(0f, 360f), 0f));
            pool.transform.localScale = Vector3.one * UnityEngine.Random.Range(0.8f, 1.3f);
            pool.GetComponent<Renderer>().sharedMaterial = bloodPool;
        }
    }
}
