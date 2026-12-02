using UnityEngine;

namespace ZingPlay.BusRush
{
    /// <summary>
    /// Spawns passengers in a queue at the bottom of the screen.
    /// One tap on a passenger boards them — no drag, no tutorial text.
    /// </summary>
    public class PassengerSpawner : MonoBehaviour
    {
        public Transform spawnPoint;
        public Sprite passengerSprite;
        public float spacing = 1.1f;
        public int maxOnScreen = 6;

        float timer;

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.State != GameState.Playing) return;
            timer -= Time.deltaTime;
            if (timer > 0) return;
            timer = LevelManager.GetSpawnIntervalForLevel(gm.level);
            SpawnOne();
        }

        void SpawnOne()
        {
            if (transform.childCount >= maxOnScreen) return;
            var colors = LevelManager.GetColorsForLevel(GameManager.Instance.level);
            var c = colors[Random.Range(0, colors.Length)];
            bool vip = LevelManager.HasVIP(GameManager.Instance.level) && Random.value < 0.12f;

            var go = new GameObject("Passenger_" + c);
            go.transform.SetParent(transform);
            int index = transform.childCount - 1;
            go.transform.position = spawnPoint.position + Vector3.right * spacing * index;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = passengerSprite != null ? passengerSprite : Resources.Load<Sprite>("PassengerSprite");
            var col = go.AddComponent<BoxCollider2D>();
            col.size = Vector2.one;
            var p = go.AddComponent<Passenger>();
            p.Setup(c, vip);
        }
    }
}
