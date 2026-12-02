using System;
using UnityEngine;

namespace ZingPlay.BusRush
{
    public enum PassengerColor { Red, Blue, Green, Yellow }

    /// <summary>
    /// One passenger in the queue. Tap = try to board the bus of the same colour.
    /// Wrong bus = life lost. This is the whole game — keep it instant.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
    public class Passenger : MonoBehaviour
    {
        public PassengerColor color;
        public bool isVIP;

        SpriteRenderer sr;
        bool walking;
        Vector3 targetPos;
        Action onArrived;
        Vector3 baseScale = Vector3.one;

        void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
        }

        public void Setup(PassengerColor c, bool vip = false)
        {
            color = c;
            isVIP = vip;
            if (sr == null) sr = GetComponent<SpriteRenderer>();
            sr.color = BusColors.ToUnityColor(c);
            baseScale = vip ? Vector3.one * 1.25f : Vector3.one;
            transform.localScale = baseScale;
        }

        public void WalkToAndBoard(Vector3 busPos, Action arrivedCallback)
        {
            walking = true;
            targetPos = busPos;
            onArrived = arrivedCallback;
            var col = GetComponent<BoxCollider2D>();
            if (col != null) col.enabled = false;
        }

        void Update()
        {
            if (walking)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPos, 14f * Time.deltaTime);
                if (Vector3.Distance(transform.position, targetPos) < 0.1f)
                {
                    walking = false;
                    onArrived?.Invoke();
                    Destroy(gameObject);
                }
                return;
            }

            // Level 1 visual-only hint (no tutorial text): gentle pulse before first board.
            var gm = GameManager.Instance;
            if (gm != null && gm.level == 1 && gm.BoardedCount == 0 && gm.State == GameState.Playing)
            {
                float s = 1f + 0.08f * Mathf.Sin(Time.time * 5f);
                transform.localScale = baseScale * s;
            }
            else if (transform.localScale != baseScale)
            {
                transform.localScale = baseScale;
            }
        }

        void OnMouseDown()
        {
            if (walking) return;
            if (GameManager.Instance == null) return;
            if (GameManager.Instance.State != GameState.Playing) return;
            BusManager.Instance?.TryBoard(this);
        }
    }

    public static class BusColors
    {
        public static Color ToUnityColor(PassengerColor c)
        {
            switch (c)
            {
                case PassengerColor.Red: return new Color(1f, 0.30f, 0.42f);      // #FF4D6D
                case PassengerColor.Blue: return new Color(0.42f, 0.17f, 1f);     // #6C2BFF
                case PassengerColor.Green: return new Color(0.16f, 0.75f, 0.55f);
                default: return new Color(1f, 0.84f, 0.04f);                     // #FFD60A
            }
        }

        public static string ToPersianName(PassengerColor c)
        {
            switch (c)
            {
                case PassengerColor.Red: return "قرمز";
                case PassengerColor.Blue: return "آبی";
                case PassengerColor.Green: return "سبز";
                default: return "زرد";
            }
        }
    }
}
