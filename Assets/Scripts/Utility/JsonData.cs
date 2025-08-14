using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

public class UserData
{
    public static BestScoreData bestScoreData;

    public static void SaveData()
    {
        PlayerPrefs.SetString(JsonData.PP_USER_DATA, JsonConvert.SerializeObject(bestScoreData));
    }

    public static void LoadData()
    {
        var stringJson = PlayerPrefs.GetString(JsonData.PP_USER_DATA);
        Debug.Log(" UserData json : " + stringJson);
        bestScoreData = JsonConvert.DeserializeObject<BestScoreData>(stringJson);
    }
}

public class JsonData
{
    public const string PP_USER_DATA = "USERDATAPREFAB";
}
