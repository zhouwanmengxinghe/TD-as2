using UnityEngine;
[System.Serializable]
public class Turdata 
{
public GameObject turretPrefab;
 public int cost;
 public GameObject UpgradedPrefab1;
 public int costUpgraded1;
 public GameObject UpgradedPrefab2;
 public int costUpgraded2;
 public TurretType type;
}
public enum TurretType
{
    turret1,
    turret2,
   turret3,
   turret4
}