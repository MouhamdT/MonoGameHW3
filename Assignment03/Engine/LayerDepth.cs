namespace Assignment03;

//turns a sorting order into the 0 to 1 depth that monogame needs
public static class LayerDepth
{
    public const int MaxSortingOrder = 100;

    public static float FromSortingOrder(int sortingOrder)
    {
        return (float)sortingOrder / MaxSortingOrder;
    }
}
