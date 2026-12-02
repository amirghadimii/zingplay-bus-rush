using System.Collections.Generic;
using UnityEngine;

namespace ZingPlay.BusRush
{
    /// <summary>
    /// Owns the buses on screen. Tap a passenger -> find bus of same colour -> board or lose a life.
    /// </summary>
    public class BusManager : MonoBehaviour
    {
        public static BusManager Instance { get; private set; }

        [Header("Assign in SceneBuilder")]
        public List<Bus> buses = new List<Bus>();
        public Transform busParent;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public void TryBoard(Passenger p)
        {
            foreach (var bus in buses)
            {
                if (bus.color == p.color && bus.filled < bus.capacity)
                {
                    if (bus.TryAdd(p))
                    {
                        Destroy(p.gameObject);
                        if (bus.filled >= bus.capacity) bus.Depart();
                        GameManager.Instance?.OnPassengerBoarded(p.color, p.isVIP ? 25 : 10);
                        return;
                    }
                }
            }
            // No matching bus with space, or wrong colour tapped first — wrong move.
            GameManager.Instance?.OnWrongBoard();
        }

        public void OnBusDeparted(Bus oldBus)
        {
            // Replace with a fresh bus of the same colour / line.
            var c = oldBus.color;
            var line = oldBus.lineNumber;
            var pos = oldBus.transform.position;
            buses.Remove(oldBus);
            Destroy(oldBus.gameObject);
            var go = new GameObject("Bus_" + c);
            go.transform.SetParent(busParent);
            go.transform.position = new Vector3(-6f, pos.y, pos.z);
            var bus = go.AddComponent<Bus>();
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Resources.Load<Sprite>("BusSprite");
            bus.Setup(c, line);
            buses.Add(bus);
            // Slide-in: simple lerp in Bus? Keep position snap for v1, polish in T3.
            go.transform.position = pos;
        }
    }
}
