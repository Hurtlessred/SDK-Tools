namespace SDKTools
{
    public interface IBrakable
    {
        string name { get; }

        void OnBrake();
    }
}
