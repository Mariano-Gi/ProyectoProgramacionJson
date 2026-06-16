public interface IRepository<T>
{
    List<T> LeerTodos();
    void GuardarTodos(
        List<T> items);
}