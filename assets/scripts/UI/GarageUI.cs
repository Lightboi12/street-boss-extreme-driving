using UnityEngine;
using UnityEngine.UI;

public class GarageUI : MonoBehaviour
{
    public CarCatalog catalog;
    public Transform showroomPoint;
    public Text nameText, statsText, coinsText, actionText;
    public float spinSpeed = 25f;

    int index; GameObject preview;

    void Start() { SaveSystem.Load(); index = 0; Show(); }
    void Update() { if (preview) preview.transform.Rotate(0, spinSpeed * Time.deltaTime, 0); }

    public void Next() { index = (index + 1) % catalog.cars.Length; Show(); }
    public void Prev() { index = (index - 1 + catalog.cars.Length) % catalog.cars.Length; Show(); }

    void Show()
    {
        if (preview) Destroy(preview);
        var e = catalog.cars[index];
        preview = Instantiate(e.prefab, showroomPoint.position, showroomPoint.rotation);
        foreach (var rb in preview.GetComponentsInChildren<Rigidbody>()) rb.isKinematic = true;
        foreach (var cc in preview.GetComponentsInChildren<CarController>()) cc.enabled = false;
        Refresh();
    }

    void Refresh()
    {
        var s = catalog.cars[index].stats;
        bool owned = SaveSystem.Data.unlockedCars.Contains(s.carId);
        nameText.text = s.displayName + "  (" + s.category + ")";
        statsText.text = $"Top speed {s.topSpeedKmh:0} km/h\nPower {s.motorTorque:0}\nGrip {s.grip:0.0}";
        coinsText.text = SaveSystem.Data.coins.ToString();
        actionText.text = owned ? (SaveSystem.Data.selectedCar == s.carId ? "SELECTED" : "SELECT") : "BUY " + s.price;
    }

    public void OnAction()
    {
        var s = catalog.cars[index].stats;
        if (!SaveSystem.Data.unlockedCars.Contains(s.carId))
        {
            if (!SaveSystem.SpendCoins(s.price)) return;       // not enough coins
            SaveSystem.Data.unlockedCars.Add(s.carId);
        }
        SaveSystem.Data.selectedCar = s.carId;
        SaveSystem.Save(); Refresh();
    }

    public void SetColor(string hex) { SaveSystem.Data.carColorHex = hex; SaveSystem.Save(); }
    public void SetPlate(string plate) { SaveSystem.Data.plate = plate.ToUpperInvariant(); SaveSystem.Save(); }
}
