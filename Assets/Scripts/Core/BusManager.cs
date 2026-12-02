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
                        bool full = bus.filled >= bus.capacity;
                        int reward = p.isVIP ? 25 : 10;
                        var pColor = p.color;
                        p.WalkToAndBoard(bus.transform.position, () =>
                        {
                            if (full)
                            {
                                bus.Depart();
                                GameManager.Instance?.AddCoins(40);
                            }
                            GameManager.Instance?.OnPassengerBoarded(pColor, reward);
                        });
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
            var oldSr = oldBus.GetComponent<SpriteRenderer>();
            var oldSprite = oldSr != null ? oldSr.sprite : null;
            buses.Remove(oldBus);
            Destroy(oldBus.gameObject);
            var go = new GameObject("Bus_" + c);
            go.transform.SetParent(busParent);
            go.transform.position = pos;
            var bus = go.AddComponent<Bus>();
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = oldSprite != null ? oldSprite : Resources.Load<Sprite>("BusSprite");
            bus.Setup(c, line);
            buses.Add(bus);
        }
    }
}
