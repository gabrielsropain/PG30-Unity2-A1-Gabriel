using UnityEngine;

//All the data is here so that we can do standardization of the towers.

[CreateAssetMenu(fileName = "SOTower", menuName = "Scriptable Objects/SOTower")]
public class SOTower : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string displayName;

    [Header("Attributes")]
    [SerializeField] private float range = 6f;
    [SerializeField] private float damageDealt = 5f;
    [SerializeField] private float reloadTime = 4f;
    [SerializeField] private Color towerColor = Color.white;
    [SerializeField] private LayerMask enemy;

    //Getters

    public string DisplayName => displayName;
    public float Range => range;
    public float DamageDealt => damageDealt;
    public float ReloadTime => reloadTime;
    public Color TowerColor => towerColor;
    public LayerMask Enemy => enemy;

}
