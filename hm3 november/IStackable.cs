namespace hm3_november
{
    internal interface IStackable
    {
        int Count { get; }
        void AddOne();
        void RemoveOne();
    }
}
