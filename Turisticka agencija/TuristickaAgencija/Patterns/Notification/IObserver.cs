namespace TuristickaAgencija.Patterns
{
    public interface INotificationObserver<in T>
    {
        void Update(T data);
    }

    public interface INotificationSubject<T>
    {
        void Attach(INotificationObserver<T> observer);

        void Detach(INotificationObserver<T> observer);

        void Notify(T data);
    }

    public enum NotificationType
    {
        ClientAdded,
        ClientUpdated,
        ClientDeleted,
        ReservationCreated,
        ReservationCancelled,
        ReservationCompleted,
        ReservationUpdated, // Added this line
        PackageAdded,
        PackageUpdated,
        PackageDeleted,
        DatabaseBackupCompleted,
        ConfigurationChanged
    }

    public class Notification
    {
        public NotificationType Type { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public object? Data { get; set; }
        
        public Notification(NotificationType type, string message, object? data = null)
        {
            Type = type;
            Message = message;
            Data = data;
        }
    }
}
