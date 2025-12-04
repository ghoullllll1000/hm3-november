namespace hm3_november
{
    internal interface ISellable
    {
        int Price { get; }
        void Sell(Character user);
    }
}
