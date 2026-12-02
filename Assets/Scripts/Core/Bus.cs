using UnityEngine;

namespace ZingPlay.BusRush
{
    /// <summary>
    /// One bus. Capacity 4. When full it departs (scale-out + move right) and a new empty bus arrives.
    /// Tehran BRT theme: line number shown on the bus (1, 2, 7).
    /// </summary>
    public class Bus : MonoBehaviour
    {
        public PassengerColor color;
        public int lineNumber = 1;
        public int capacity = 4;
        public int filled;

        SpriteRenderer sr;
        bool departing;

        void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();
        }

        public void Setup(PassengerColor c, int line)
        {
            color = c;
            lineNumber = line;
            filled = 0;
            departing = false;
            if (sr == null) sr = GetComponent<SpriteRenderer>();
            sr.color = BusColors.ToUnityColor(c);
            transform.localScale = Vector3.one;
        }

        public bool TryAdd(Passenger p)
        {
            if (departing || filled >= capacity) return false;
            if (p.color != color) return false;
            filled++;
            return true;
        }

        public void Depart()
        {
            departing = true;
            // Simple depart animation: move right + shrink. BusManager spawns replacement.
            LeanOut();
        }

        void LeanOut()
        {
            // No DOTween dependency: animate in Update via departing flag.
        }

        void Update()
        {
            if (!departing) return;
            transform.position += Vector3.right * 8f * Time.deltaTime;
            transform.localScale = Vector3.MoveTowards(transform.localScale, Vector3.zero, Time.deltaTime * 2f);
            if (transform.localScale.x <= 0.05f)
            {
                departing = false;
                BusManager.Instance?.OnBusDeparted(this);
            }
        }
    }
}
