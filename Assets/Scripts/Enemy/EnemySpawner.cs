using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private const float MIN_SPAWN_TIME = 3f;

    [SerializeField] private GameObject _enemyPrefab;
    [SerializeField] private PlayerController _player;
    [SerializeField] private List<Transform> _spawnPoint;
    [SerializeField] private float _spawnTime;
    [SerializeField] private float _decreaseSpawnTime;

    private float _spawnCooldown;

    // ------------------------------
    private void Update() => CoolDown();
    // ------------------------------

    private void CoolDown()
    {
        if (!GameManager.Instance.IsPlaying) return;

        _spawnCooldown += Time.deltaTime;

        if (_spawnTime < _spawnCooldown)
        {
            SpawnEnemy();
            _spawnCooldown = 0;
            _spawnTime = Mathf.Max(_spawnTime - _decreaseSpawnTime, MIN_SPAWN_TIME);
        }
    }

    private void SpawnEnemy()
    {
        Vector3 spawnPosition = _spawnPoint[Random.Range(0, _spawnPoint.Count)].position;

        GameObject enemy = Instantiate(_enemyPrefab, spawnPosition, Quaternion.identity);
        enemy.GetComponent<EnemyController>().SetPlayer(_player);
    }
}
