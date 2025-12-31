using System.Collections.Generic;
using UnityEngine;

namespace DataToScriptableObject
{
    [CreateAssetMenu(fileName = "ItemDatabase", menuName = "Data/Item Database")]
    public class ItemDatabase : ScriptableObject
    {
        public List<ItemData> Items = new List<ItemData>();

        public ItemData GetItemByID(int id)
        {
            return Items.Find(item => item.ID == id);
        }

        public ItemData GetItemByName(string name)
        {
            return Items.Find(item => item.Name == name);
        }
    }
}
