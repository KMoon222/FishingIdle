using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using UnityEngine;






[System.Serializable]
public class GameData
{
    public int money;
}


public class GameManager : MonoBehaviour
{

    GameData myData = new GameData();








    public List<Upgrade> upgrades = new List<Upgrade>();


    void Start()
    {


        string json = File.ReadAllText(savegame.json);
        myData = JsonUtility.FromJson<GameData>(json);



    }


    private void OnApplicationQuit()
    {
        string filePath = Path.Combine(Application.persistentDataPath, "savegame.json");
        File.WriteAllText(filePath, JsonUtility.ToJson(myData));



        File.AppendAllText(_textFile, $"Game started: {DateTime.Now}\n");

    }




    void Update()
    {
   
    }




    public Dictionary<string, int> moneyCounter = new Dictionary<string, int>
    {
        { "Coins", 0 },
        { "Gems", 0 }
    };


    public void UpdateCoins(string coins, int change)
    {
        moneyCounter[coins] += change;
    }



    private string _dataPath;
    private string _textFile;
    void Awake()
    {
        _dataPath = Application.persistentDataPath + "/Player_Data/";
        Debug.Log(_dataPath);
        _textFile = _dataPath + "Save_Data.txt";
        if (File.Exists(_textFile))
        {
            Debug.Log("File already exists...");
            return;
        }
        File.WriteAllText(_textFile, "<SAVE DATA>\n", Encoding.UTF8);
        //File.WriteAllText(_textFile, "<SAVE DATA>\n");
        Debug.Log("New file created!");
    }



}

public class Upgrade
{
    public string clickUpgrade;
    public string passiveSpeedUpgrade;
    public string passiveAmountUpgrade;

}


public enum UpgradeState{ Locked, Available, Purchased}



public enum ResourceType { Coins, Gems }


//struct UpgradeEffect { float, ResourceType }






























