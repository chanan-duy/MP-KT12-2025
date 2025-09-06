namespace MP_KT12_2025;

public interface IFactory<out T>
{
    public T Create();
}
