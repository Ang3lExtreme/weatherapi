namespace WeatherAPI.Core.Enums
{
    /// <summary>
    /// Representa as diferentes condições climáticas possíveis
    /// </summary>
    public enum WeatherCondition
    {
        Clear = 1,
        PartlyCloudy = 2,
        Cloudy = 3,
        Overcast = 4,
        Mist = 5,
        Fog = 6,
        LightRain = 7,
        ModerateRain = 8,
        HeavyRain = 9,
        Thunderstorm = 10,
        LightSnow = 11,
        ModerateSnow = 12,
        HeavySnow = 13,
        Sleet = 14,
        Hail = 15,
        Tornado = 16,
        Hurricane = 17
    }

    /// <summary>
    /// Representa a intensidade do vento
    /// </summary>
    public enum WindIntensity
    {
        Calm = 0,           // 0-1 km/h
        LightAir = 1,       // 1-5 km/h
        LightBreeze = 2,    // 6-11 km/h
        GentleBreeze = 3,   // 12-19 km/h
        ModerateBreeze = 4, // 20-28 km/h
        FreshBreeze = 5,    // 29-38 km/h
        StrongBreeze = 6,   // 39-49 km/h
        NearGale = 7,       // 50-61 km/h
        Gale = 8,           // 62-74 km/h
        SevereGale = 9,     // 75-88 km/h
        Storm = 10,         // 89-102 km/h
        ViolentStorm = 11,  // 103-117 km/h
        Hurricane = 12      // 118+ km/h
    }

    /// <summary>
    /// Representa a direção cardinal do vento
    /// </summary>
    public enum WindDirection
    {
        North = 0,
        NorthNorthEast = 1,
        NorthEast = 2,
        EastNorthEast = 3,
        East = 4,
        EastSouthEast = 5,
        SouthEast = 6,
        SouthSouthEast = 7,
        South = 8,
        SouthSouthWest = 9,
        SouthWest = 10,
        WestSouthWest = 11,
        West = 12,
        WestNorthWest = 13,
        NorthWest = 14,
        NorthNorthWest = 15
    }

    /// <summary>
    /// Representa o tipo de alerta meteorológico
    /// </summary>
    public enum AlertType
    {
        None = 0,
        Advisory = 1,
        Watch = 2,
        Warning = 3,
        Emergency = 4
    }

    /// <summary>
    /// Representa a severidade do alerta
    /// </summary>
    public enum AlertSeverity
    {
        Minor = 1,
        Moderate = 2,
        Severe = 3,
        Extreme = 4
    }
}

