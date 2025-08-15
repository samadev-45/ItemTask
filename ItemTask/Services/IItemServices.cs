using ItemTask.Models;

namespace ItemTask.Services
{
    public interface IItemServices
    {
        List<Items> GetAll();

        Items GetById(int id);
        Items Add(Items item);

        bool Update(int id,Items item);
        bool Delete(int id);
    }
}
