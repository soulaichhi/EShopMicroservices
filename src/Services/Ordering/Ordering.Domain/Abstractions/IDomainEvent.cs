using MediatR;

namespace Ordering.Domain.Abstractions
{
    public interface IDomainEvent: INotification
    {
        Guid EventId => Guid.NewGuid();
        public DateTime occuredOn => DateTime.Now;
        public string EventType => GetType().AssemblyQualifiedName;
    }
}
