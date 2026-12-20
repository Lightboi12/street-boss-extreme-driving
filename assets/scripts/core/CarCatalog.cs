using UnityEngine;

[CreateAssetMenu(menuName = "StreetBoss/Car Catalog")]
public class CarCatalog : ScriptableObject
{
    [System.Serializable]
    public class Entry { public CarStats stats; public GameObject prefab; }
    public Entry[] cars;

    public Entry Find(string id)
    {
        foreach (var e in cars) if (e.stats && e.stats.carId == id) return e;
        return cars.Length > 0 ? cars[0] : null;
    }
}
