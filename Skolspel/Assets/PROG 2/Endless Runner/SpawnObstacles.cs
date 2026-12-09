using UnityEngine;

namespace EndlessRunner
{
    public class SpawnObstacles : MonoBehaviour
    {
        [SerializeField] private GameObject obstacleObject;
        [SerializeField] private Vector2 spawnBounds;
        [SerializeField] private float spawnDistance;
        [SerializeField] private Vector2 spawnFrequency;

        private float spawnTimer = 0f;

        void Update()
        {
            spawnTimer -= Time.deltaTime;
            if (spawnTimer < 0)
            {
                SpawnObstacle();
                spawnTimer = Random.Range(spawnFrequency.x, spawnFrequency.y);
            }
        }
        
        private void SpawnObstacle()
        {
            float x = Random.Range(spawnBounds.x, spawnBounds.y);
            float y = 0f;
            float z = transform.position.z + spawnDistance;

            x = Mathf.Round(x);
            Vector3 position = new Vector3(x, y, z);
            Instantiate(obstacleObject, position, Quaternion.identity);
        }
    }
}
