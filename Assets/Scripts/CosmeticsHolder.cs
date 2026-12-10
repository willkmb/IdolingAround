using System.Collections.Generic;
using UnityEngine;

public class CosmeticsHolder : MonoBehaviour
{
    public List<Material> unownedCosmetics;
    public List<Material> ownedCosmetics;

    [SerializeField] MeshRenderer renderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void BuyCosmetic(Material material)
    {
        unownedCosmetics.Remove(material);
        ownedCosmetics.Add(material);
    }

    public void EquipCosmetic(Material material)
    {
        renderer.material = material;
    }
}
