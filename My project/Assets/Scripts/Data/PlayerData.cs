using UnityEngine;
using System.Collections.Generic;

public static class PlayerData
{
    private static int nowMoney;
    private const int maxMoney = 9999999;
    private static int level = 1;
    private static int exp = 0;
    private static List<PlayerStatus> expList;
    public static event System.Action OnLevelUp;
    public static event System.Action<int, int> OnExpChanged;
    public const float FireInterval = 1.0f;

    public static int Money
    {
        get { return nowMoney; }
    }

    public static int Level
    {
        get { return level; }
    }

    public static int Exp
    {
        get { return exp; }
    }

    public static void AddMoney(int amount)
    {
        if(amount <= 0)
        {
            return;
        }
        nowMoney += amount;
        if(nowMoney > maxMoney)
        {
            nowMoney = maxMoney;
        }
    }

    public static void AddExp(int amount)
    {
        if (amount <= 0)
        {
            return;
        }
        exp += amount;
        while (expList != null && level < expList.Count && exp >= expList[level - 1].needExp)
        {
            exp -= expList[level - 1].needExp;
            level++;
            OnLevelUp?.Invoke();
        }
        OnExpChanged?.Invoke(exp, NextLevelExp());
    }

    public static bool TrySpend(int amount)
    {
        if(amount <= 0)
        {
            return false;
        }
        if(nowMoney < amount)
        {
            return false;
        }
        else
        {
            nowMoney -= amount;
            return true;
        }
    }

    public static void SetStatusList(List<PlayerStatus> list)
    {
        expList = list;
    }

    public static void LoadData(int money,int level,int exp)
    {
        if(money < 0 || money > maxMoney)
        {
            return;
        }
        if(expList == null)
        {
            return;
        }
        if(level < 1 || level > expList.Count)
        {
            return;
        }
        if(exp < 0)
        {
            return;
        }

        PlayerData.nowMoney = money;
        PlayerData.level = level;
        PlayerData.exp = exp;
    }

    public static int NextLevelExp()
    {
        if(expList == null)
        {
            return 0;
        }
        if(level < 1 || level > expList.Count)
        {
            return 0;
        }
        return expList[level - 1].needExp;
    }

    public static int NowHp()
    {
        if(expList == null)
        {
            return 0;
        }
        if(level < 1 || level > expList.Count)
        {
            return 0;
        }
        return expList[level - 1].hp;
    }

    public static int MaxHp()
    {
        if(expList == null)
        {
            return 0;
        }
        if(level < 1 || level > expList.Count)
        {
            return 0;
        }
        return expList[level - 1].hp;
    }

    public static int NowAttack()
    {
        if(expList == null)
        {
            return 0;
        }
        if(level < 1 || level > expList.Count)
        {
            return 0;
        }
        return expList[level - 1].attack;
    }

}
