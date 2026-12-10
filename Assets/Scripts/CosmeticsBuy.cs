using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CosmeticsBuy : MonoBehaviour
{
    CosmeticsHolder cosHolder;
    GemCounter gemCounter;

    [SerializeField] Material thisCosmetic;
    [SerializeField] int price;
    [SerializeField] TMP_Text text;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cosHolder = FindAnyObjectByType<CosmeticsHolder>();
        gemCounter = FindAnyObjectByType<GemCounter>();

        if (cosHolder.ownedCosmetics.Contains(thisCosmetic))
        {
            text.SetText("Owned");
        }
        else
        {
            text.SetText("£" + price);
        }
    }

    public void CosmeticClick()
    {        
        if (!cosHolder.ownedCosmetics.Contains(thisCosmetic))
        {
            if (gemCounter.gems >= price)
            {
                BuyCosmetic(price);
                text.SetText("Owned");
            }
        }

        else
        {
            EquipCosmetic(thisCosmetic);
        }
    }

    void BuyCosmetic(int cost)
    {
        gemCounter.UpdateCounterExternal(cost);
        cosHolder.BuyCosmetic(thisCosmetic);
    }

    void EquipCosmetic(Material selectedMat)
    {
        cosHolder.EquipCosmetic(selectedMat);
    }
}
