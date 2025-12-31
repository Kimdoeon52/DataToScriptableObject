using UnityEngine;

namespace DataToScriptableObject
{
    [CreateAssetMenu(fileName = "NewItem", menuName = "Data/Item Data")]
    public class ItemData : ScriptableObject
    {
        public int ID;
        public string Name;
        public string Description;
        public int Price;
        public float Weight;
        public bool IsStackable;
        public int MaxStackSize;
        public ItemType Type;
        public Vector3 ModelOffset;
        public Color IconColor;
    }

    public enum ItemType
    {
        Weapon,
        Armor,
        Consumable,
        Material,
        Quest
    }
}
