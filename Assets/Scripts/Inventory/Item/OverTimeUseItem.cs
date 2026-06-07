abstract class OverTimeUseItem : Item
{
    public abstract bool CanUse(ItemUseContext context);
    public abstract bool Use(ItemUseContext context, float deltaTime);
}