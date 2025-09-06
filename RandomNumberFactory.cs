namespace MP_KT12_2025;

public class RandomNumberFactory : IFactory<int>
{
    public int Create()
    {
        return Random.Shared.Next(0, 1_001);
    }
}
