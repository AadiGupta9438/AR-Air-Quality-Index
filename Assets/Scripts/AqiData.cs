using System;

[Serializable]
public class AqiData
{
    public string status;
    public Data data; // This will hold the main data object
}

[Serializable]
public class Data
{
    public int aqi; // The main AQI number
    public Iaqi iaqi; // The "individual pollutants" object
    // You can add more fields here like 'city', 'time', etc.
}

[Serializable]
public class Iaqi
{
    // Note: The "v" stands for "value"
    public Pollutant pm25;
    public Pollutant o3;
    public Pollutant so2;
    public Pollutant no2;
    public Pollutant co;
    public Pollutant pm10;
}

[Serializable]
public class Pollutant
{
    public float v;
}