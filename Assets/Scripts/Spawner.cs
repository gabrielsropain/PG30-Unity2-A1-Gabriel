using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;


public class Spawner : MonoBehaviour
{
    [SerializeField] private InputActionReference spawnAction;
    [SerializeField] private InputActionReference pointAction;
    [SerializeField] private InputActionReference tower1Action;
    [SerializeField] private InputActionReference tower2Action;
    [SerializeField] private InputActionReference spawnEnemyAction;
    [SerializeField] private LayerMask _groundMask;
    [SerializeField] private float _maxRayDistance = 500f;
    [SerializeField] private GameObject _objectiveTowerPrefab;
    [SerializeField] private GameObject _areaTowerPrefab;
    [SerializeField] private GameObject _enemyPrefab;
    [SerializeField] private Transform _enemySpawnArea;
    [SerializeField] private Transform mainBase;
    private float _heightOffset = 1f;
    private bool _tower1 = false;
    private bool _tower2 = false;

    protected virtual void OnEnable()
    {
        spawnAction.action.Enable();
        pointAction.action.Enable();
        tower1Action.action.Enable();
        tower2Action.action.Enable();
        spawnEnemyAction.action.Enable();
    }

    void Update()
    {
        TowerSelection();
        if (_tower1 == true)
        {
            if (spawnAction.action.WasPressedThisFrame())
            {
                TrySpawnAtPointer1();
            }
        }
        if(_tower2 == true)
        {
            if (spawnAction.action.WasPressedThisFrame())
            {
                TrySpawnAtPointer2();
            }
        }
        if (spawnEnemyAction.action.WasPressedThisFrame())
        {
            SpawnEnemy();
        }
    }

    private void SpawnEnemy()
    {
        GameObject enemy = Instantiate(_enemyPrefab, _enemySpawnArea.position + Vector3.up * _heightOffset, Quaternion.identity);
        Enemy newEnemy = enemy.GetComponent<Enemy>();
        newEnemy.mainBase = mainBase;
    }

    private void TrySpawnAtPointer1()
    {
        if (TryGetPointerAtGround(out RaycastHit hit))
        {
            SpawnerTower1(hit.point);
        }
    }
    private void TrySpawnAtPointer2()
    {
        if (TryGetPointerAtGround(out RaycastHit hit))
        {
            SpawnerTower2(hit.point);
        }
    }

    private void SpawnerTower1(Vector3 point)
    {
        if (NavMesh.SamplePosition(point, out NavMeshHit navHit, 2f, NavMesh.AllAreas))
        {
            GameObject entity = Instantiate(_objectiveTowerPrefab, point, Quaternion.identity);
        }
    }
    private void SpawnerTower2(Vector3 point)
    {
        if (NavMesh.SamplePosition(point, out NavMeshHit navHit, 2f, NavMesh.AllAreas))
        {
            GameObject entity = Instantiate(_areaTowerPrefab, point, Quaternion.identity);
        }
    }

    private bool TryGetPointerAtGround(out RaycastHit hit)
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            hit = default;
            return false;
        }
        Ray ray = cam.ScreenPointToRay(pointAction.action.ReadValue<Vector2>());
        return Physics.Raycast(ray, out hit, _maxRayDistance, _groundMask);
    }

    private void TowerSelection()
    {
        if (tower1Action.action.WasPressedThisFrame())
        {
            _tower1 = true;
            _tower2 = false;
        }
        if (tower2Action.action.WasPressedThisFrame())
        {
            _tower2 = true;
            _tower1 = false;
        }
    }
}
