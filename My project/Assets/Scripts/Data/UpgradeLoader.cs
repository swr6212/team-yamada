using UnityEngine;
using System.Collections.Generic;
using System.Globalization;

public class UpgradeLoader
{
    public static List<Upgrade> Load(TextAsset csv)
    {
        List<Upgrade> upgrades = new List<Upgrade>();
        string[] lines = csv.text.Split('\n');
        for(int i = 1; i < lines.Length; i++)
        {
            string[] values = lines[i].Trim().Split(',');
            if (values.Length >= 3)
            {
                Upgrade upgrade = new Upgrade();
                upgrade.id = int.Parse(values[0], CultureInfo.InvariantCulture);
                upgrade.abilityName = values[1];
                for(int j = 2; j < values.Length; j++)
                {
                    upgrade.abilityValue.Add(float.Parse(values[j], CultureInfo.InvariantCulture));
                }
                upgrades.Add(upgrade);
            }
        }
        return upgrades;
    }
}