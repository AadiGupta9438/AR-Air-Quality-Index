using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

public class AqiManager : MonoBehaviour
{
    public TextMeshProUGUI aqiText;
    // Reference to the panel image (background) if you want to color the whole card
    // If you just want to color the text, you can ignore this or remove it.
    public UnityEngine.UI.Image panelBackground;

    private string apiKey = "c6218c3d3b81e437aae5758596fb5030d33b9240"; // <--- PASTE YOUR KEY HERE

    // Data structure for parsing
    [System.Serializable]
    public class AqiData { public Data data; }
    [System.Serializable]
    public class Data { public int aqi; }

    void Start()
    {
        aqiText.text = "Loading...";
        StartCoroutine(GetLocationAndFetchAqi());
    }

    IEnumerator GetLocationAndFetchAqi()
    {
        // --- 1. Get Location (Same as before) ---
        if (!Input.location.isEnabledByUser)
        {
            aqiText.text = "Location OFF";
            yield break;
        }
        Input.location.Start();
        int maxWait = 20;
        while (Input.location.status == LocationServiceStatus.Initializing && maxWait > 0)
        {
            yield return new WaitForSeconds(1);
            maxWait--;
        }
        if (maxWait < 1 || Input.location.status == LocationServiceStatus.Failed)
        {
            aqiText.text = "Location FAILED";
            yield break;
        }

        float latitude = Input.location.lastData.latitude;
        float longitude = Input.location.lastData.longitude;
        Input.location.Stop();

        aqiText.text = "Fetching...";

        // --- 2. Fetch Data ---
        string apiUrl = $"https://api.waqi.info/feed/geo:{latitude};{longitude}/?token={apiKey}";
        using (UnityWebRequest webRequest = UnityWebRequest.Get(apiUrl))
        {
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                string json = webRequest.downloadHandler.text;
                AqiData loadedData = JsonUtility.FromJson<AqiData>(json);
                int aqi = loadedData.data.aqi;

                // --- 3. Update UI with Color Logic ---
                UpdateUI(aqi);
            }
            else
            {
                aqiText.text = "Network Error";
            }
        }
    }

    void UpdateUI(int aqi)
    {
        string status = "";
        Color statusColor = Color.white;

        // Standard AQI Scale (USEPA)
        if (aqi <= 50)
        {
            status = "Good";
            statusColor = new Color32(0, 153, 102, 255); // Green
        }
        else if (aqi <= 100)
        {
            status = "Moderate";
            statusColor = new Color32(255, 222, 51, 255); // Yellow
        }
        else if (aqi <= 150)
        {
            status = "Unhealthy for Sensitive Groups";
            statusColor = new Color32(255, 153, 51, 255); // Orange
        }
        else if (aqi <= 200)
        {
            status = "Unhealthy";
            statusColor = new Color32(204, 0, 51, 255); // Red
        }
        else if (aqi <= 300)
        {
            status = "Very Unhealthy";
            statusColor = new Color32(102, 0, 153, 255); // Purple
        }
        else
        {
            status = "Hazardous";
            statusColor = new Color32(126, 0, 35, 255); // Maroon
        }

        // Update Text
        aqiText.text = $"AQI: {aqi}\n{status}";

        // Change text color
        aqiText.color = statusColor;

        // Optional: Change panel background color (if assigned)
        if (panelBackground != null)
        {
            // Make background slightly transparent version of the status color
            panelBackground.color = new Color(statusColor.r, statusColor.g, statusColor.b, 0.8f);
            // Make text white if background is colored
            aqiText.color = Color.white;
        }
    }
}