using SemestralniProjekt.Abstract;

namespace SemestralniProjekt.Interface
{
    public interface ILoader<T>
    {
        public void load();
        public void add(User? caller, T item);

        public List<T> getAllItems();

        public T getItemById(Guid id);

        public void remove(User caller, T item);
    }
}
