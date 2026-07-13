using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    public double money;
    public double codeLines;

    // Список працівників та їх рівнів
    public List<WorkerSaveEntry> workers = new List<WorkerSaveEntry>();

    // Список придбаних покращень (зберігаємо за назвою файлу/асету)
    public List<string> purchasedUpgrades = new List<string>();

    // Престиж та мета-економіка
    public double founderShares;
    public double lifetimeEarnings;

    // Час останнього виходу для офлайн-видобутку
    public string lastSaveTime;
}

[Serializable]
public struct WorkerSaveEntry
{
    public string workerName; // Ідентифікатор працівника
    public int level;        // Поточний рівень (кількість)

    public WorkerSaveEntry(string name, int lvl)
    {
        workerName = name;
        level = lvl;
    }
}
