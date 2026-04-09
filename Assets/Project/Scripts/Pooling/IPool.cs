
public interface IPool<T>
{
    public void Clear();
    public void Release(T obj);
    public T Get();
}