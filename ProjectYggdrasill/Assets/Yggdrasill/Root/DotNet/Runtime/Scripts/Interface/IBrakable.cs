namespace Yggdrasill
{
    public interface IBrakable
    {
        string name { get; }

        void OnBrake();
    }
}
