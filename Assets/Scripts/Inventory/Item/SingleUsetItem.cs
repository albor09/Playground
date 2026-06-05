public abstract class SingleUseItem : Item
{
    public abstract bool CanUse(ItemUseContext context);
    public abstract bool Use(ItemUseContext context);
}