using GIT.TransactionIdempotency.DL.Models.AMQ;

namespace GIT.TransactionIdempotency.BL.ServiceInterfaces
{
    public interface IAmqService
    {
        /// <summary>
        /// Send message to the queue with default configuration preset
        /// </summary>
        /// <param name="message"></param>
        /// <param name="queue"></param>
        void SendMessage(string message, string queue);

        /// <summary>
        /// Send message to the queue with custom configuration
        /// </summary>
        /// <param name="message"></param>
        /// <param name="queue"></param>
        /// <param name="options"></param>
        void SendMessage(string message, string queue, AMQMessageDeliveryOptions options);
    }
}
