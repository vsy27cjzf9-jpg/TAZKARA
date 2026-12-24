namespace Tazkara.Models
{
    public class ConfirmationNotification : Notification
    {
        protected override string BuildMessage(string eventTitle)
        {
            return $"Votre réservation pour {eventTitle} est confirmée.";
        }
    }

    public class ReminderNotification : Notification
    {
        protected override string BuildMessage(string eventTitle)
        {
            return $"Rappel : votre événement {eventTitle} approche.";
        }
    }

    public class PromotionNotification : Notification
    {
        protected override string BuildMessage(string eventTitle)
        {
            return $"Découvrez les offres pour {eventTitle}.";
        }
    }

    public class CapacityAlertNotification : Notification
    {
        protected override string BuildMessage(string eventTitle)
        {
            return $"Attention : {eventTitle} est presque complet.";
        }
    }
}