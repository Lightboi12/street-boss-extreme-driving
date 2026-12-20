using UnityEngine;

/// Put on an object in the first scene. Loads save data, applies graphics, spawns the selected car.
public class GameBootstrap : MonoBehaviour
{
    public CarCatalog catalog;
    public Transform spawnPoint;
    public CameraRig cameraRig;
    public GameObject keyboardInputObject;   // optional

    public CarController Player { get; private set; }

    void Start()
    {
        SaveSystem.Load();
        GraphicsPreset.Apply(SaveSystem.Data.graphicsQuality);
        Application.runInBackground = false;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Spawn(SaveSystem.Data.selectedCar);
    }

    public void Spawn(string carId)
    {
        if (Player) Destroy(Player.gameObject);
        var entry = catalog.Find(carId);
        var go = Instantiate(entry.prefab, spawnPoint.position, spawnPoint.rotation);
        Player = go.GetComponent<CarController>();
        Player.stats = entry.stats; Player.ApplyStats();
        if (ColorUtility.TryParseHtmlString(SaveSystem.Data.carColorHex, out Color c))
            foreach (var r in go.GetComponentsInChildren<Renderer>())
                if (r.CompareTag("CarBody")) r.material.color = c;
        if (cameraRig) cameraRig.target = go.transform;
    }

    void OnApplicationPause(bool paused) { if (paused) SaveSystem.Save(); }
    void OnApplicationQuit() => SaveSystem.Save();
}
