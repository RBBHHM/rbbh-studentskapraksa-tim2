using Apache.NMS;

namespace GIT.TransactionIdempotency.DL.Models.AMQ
{
    public class AMQMessageDeliveryOptions
    {
        public TimeSpan TTL { get; set; } = TimeSpan.FromMinutes(double.PositiveInfinity);
        public MsgDeliveryMode DeliveryMode { get; set; } = MsgDeliveryMode.Persistent;
        public string MessageId { get; set; } = Guid.NewGuid().ToString();
        

        public static AMQMessageDeliveryOptions SetMessageOptions(
            TimeSpan timeToLive, 
            MsgDeliveryMode msgDeliveryMode, 
            string uniqueMessageId
        )
        {
            return new()
            {
                TTL = timeToLive,
                DeliveryMode = msgDeliveryMode,
                MessageId = uniqueMessageId
            };
        }
}
}