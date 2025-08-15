using ItemTask.Models;

namespace ItemTask.Services
{
    public class ItemService:IItemServices
    {
        private List<Items> items = new List<Items>()
        {
            new Items {Id = 1, Name = "Laptop", Quantity = 1},
            new Items {Id = 2, Name= "Phone", Quantity= 2}
        };

        public List<Items> GetAll() => items;

        public Items GetById(int id)  => items.FirstOrDefault(x => x.Id == id);
        

        public Items Add(Items newItem)
        {
            newItem.Id = items.Max(p => p.Id) + 1;
            items.Add(newItem);
            return newItem;

        }

        public bool Update(int id,Items updItems)
        {
            var filt = items.FirstOrDefault(x => x.Id == id);
            if (filt == null) return false;
            filt.Name = updItems.Name;
            filt.Quantity = updItems.Quantity;
            return true;
        }

            
    }
}
