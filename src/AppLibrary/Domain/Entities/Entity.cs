namespace GaEpd.AppLibrary.Domain.Entities;

public abstract class Entity<TKey> : IEntity<TKey>
    where TKey : IEquatable<TKey>
{
    public TKey Id
    {
        get => field ?? throw new InvalidOperationException($"Uninitialized property: {nameof(Id)}");
        protected set
        {
            ArgumentNullException.ThrowIfNull(field);
            field = value;
        }
    }

    protected Entity() { }
    protected Entity(TKey id) => Id = id;
}
