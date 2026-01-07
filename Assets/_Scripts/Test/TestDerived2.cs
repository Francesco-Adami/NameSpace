using ArtLake;
using System;
using System.Collections.Generic;
using UnityEngine;

public enum DamageType
{
    Fire,
    Wind,
    Earth
}

public enum Damage
{
    Fire,
    Wind,
    Earth
}

public class TestDerived2 : TestDerived
{
    public Trictionary<int, int, float> myVar;

    public Trictionary<DamageType, Damage, float> danni;
    //public Trictionary<bool, string, float> trictionarys;

    [Space(10)] public List<int> trilist;

    Dictionary<int, int> map = new();

    public GameProgress gameProgress;
    private const string SaveKey = "PlayerData";

    public override void Testino()
    {
        base.Testino();
        Debug.Log("Testino derivato 2");
    }

    private void Awake()
    {
        gameProgress = SaveSystem.Load<GameProgress>(SaveKey);

        if (gameProgress == null) // se è la prima volta che apriamo il gioco
        {
            gameProgress = new();
        }

        gameProgress.Print();

        Testino();

        print("valore 1: " + myVar.Get(0, 0));
        print("valore 2: " + myVar.Get(0, 1));

        map.TryAdd(1, 1);
        map.TryAdd(1, 1);
        foreach (var i in map)
        {
            Debug.Log($"{i.Key} - {i.Value}");
        }

        myVar.Add(1, 0, 3.33f);
        myVar.Add(1, 0, 3.23f);
        print("valore added: " + myVar.Get(1, 0));

        SaveSystem.Save(gameProgress, SaveKey);
    }
}


[Serializable]
public class GameProgress
{
    public bool isRobotUnlocked = true;
    public bool isLadyPinkUnlocked = false;

    public Trictionary<int, string, float> congegniLevels = new();

    public int totalCurrency;

    public void Print()
    {
        Debug.Log($"isRobotUnlocked: {isRobotUnlocked}");
        Debug.Log($"isLadyPinkUnlocked: {isLadyPinkUnlocked}");
        congegniLevels.Print();
        Debug.Log($"totalCurrency: {totalCurrency}");
    }
}