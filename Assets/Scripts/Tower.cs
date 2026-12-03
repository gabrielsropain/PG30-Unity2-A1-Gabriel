using System;
using UnityEngine;
using UnityEngine.Assemblies;

public abstract class Tower : MonoBehaviour
{
    [SerializeField]protected SOTower tower;
    protected abstract void UniqueDamage();

    protected Transform currentEnemy;
    private Renderer _bodyRenderer;
    protected Collider[] enemies;
    public float reloadingProcess;
    public State currentState = State.Waiting;
    public enum State
    {
        Waiting, 
        Attacking,
        Reloading
    };

    public void Awake()
    {
        _bodyRenderer = GetComponent<Renderer>();
    }
    
    public void Start()
    {
        ApplyTint(tower.TowerColor);
    }

    public void Update()
    {
        HandleState();
    }

    protected void HandleState()
    {
        switch (currentState)
        {
            case State.Waiting:
                Waiting();
                break;
            case State.Attacking:
                Attacking();
                break;
            case State.Reloading:
                Reloading();
                break;
        }
    }
    protected void ChangeState(State newState)
    {
        if (currentState == newState) return;

        if (newState == State.Waiting) { 
            Debug.Log("The tower is waiting");
        }
        if (newState == State.Reloading) { 
            Debug.Log("The tower is reloading");
        }
        if (newState == State.Attacking) { 
            Debug.Log("The tower is attacking");
        }
        currentState = newState;
    }

    private void Reloading()
    {
        if (Time.time >= reloadingProcess)
        {
            ChangeState(State.Waiting);
        }
    }

    private void Attacking()
    {
        UniqueDamage();
        reloadingProcess = Time.time + tower.ReloadTime;
        ChangeState(State.Reloading);
    }

    private Collider[] Waiting()
    {
        enemies = Physics.OverlapSphere(transform.position, tower.Range, tower.Enemy);

        if (enemies.Length > 0)
        {
            Transform closestTarget = null;
            float closestDistance = Mathf.Infinity;

            foreach(Collider col in enemies)
            {
                float dist = Vector3.Distance(transform.position, col.transform.position);
                if (dist < closestDistance ){
                    closestDistance = dist;
                    closestTarget = col.transform;
                }
                
            }
            currentEnemy = closestTarget;
            ChangeState(State.Attacking);
        }
        return enemies;

    }

    protected void ApplyTint(Color tint)
    {
        Material mat = _bodyRenderer.material;
        mat.color = tint;
    }
}