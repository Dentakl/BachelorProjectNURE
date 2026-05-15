using UnityEngine;

public class MarketingManager : MonoBehaviour
{
    public UpgradeData[] availableUpgrades;
    public GameObject upgradeItemPrefab;
    public Transform marketingPanel;

    void Start()
    {
        foreach (UpgradeData upgrade in availableUpgrades)
        {
            GameObject newUpgradeCard = Instantiate(upgradeItemPrefab, marketingPanel);
            UpgradeItem itemScript = newUpgradeCard.GetComponent<UpgradeItem>();
            itemScript.Setup(upgrade);
        }
    }
}