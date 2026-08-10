using Apache.NMS;
using Apache.NMS.ActiveMQ;
using GIT.TransactionIdempotency.BL.ServiceInterfaces;
using GIT.TransactionIdempotency.DL.Models.AMQ;
using GIT.TransactionIdempotency.Helpers.Constants;
using System.Xml.Linq;

namespace GIT.TransactionIdempotency.BL.Services
{
    public class AmqService : IAmqService
    {
        private readonly ILogger<AmqService> _logger;
        private Apache.NMS.ISession _session;
        private IConnection _connection;
        private string? _correlationId = string.Empty;

        public AmqService(ILogger<AmqService> logger, IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            AddCorrelationIdHeaderToAMQ(httpContextAccessor);
            ConnectToAMQBroker(configuration);
        }

         /// <inheritdoc/>
        public void SendMessage(string message, string queue)
        {
            IDestination destination = _session.GetQueue(queue);

            using var producer = _session.CreateProducer(destination);
            producer.DeliveryMode = MsgDeliveryMode.Persistent;

            ITextMessage textMessage = _session.CreateTextMessage(message);
            textMessage.NMSMessageId = Guid.NewGuid().ToString();
            textMessage.NMSCorrelationID = _correlationId;

            producer.Send(textMessage);
        }

        /// <inheritdoc/>
        public void SendMessage(string message, string queue, AMQMessageDeliveryOptions options)
        {
            IDestination destination = _session.GetQueue(queue);

            using var producer = _session.CreateProducer(destination);
            producer.DeliveryMode = options.DeliveryMode;

            ITextMessage textMessage = _session.CreateTextMessage(message);
            textMessage.NMSTimeToLive = options.TTL;
            textMessage.NMSMessageId = options.MessageId;
            textMessage.NMSCorrelationID = _correlationId;

            producer.Send(textMessage);
        }

        private void ConnectToAMQBroker(IConfiguration configuration)
        {
            try
            {
                var brokerUri = configuration["AMQ_BROKER_URI"].ToString();
                var amqUsername = configuration["AMQ_USERNAME"].ToString();
                var amqPassword = configuration["AMQ_PASSWORD"].ToString();

                // Create a Connection Factory
                IConnectionFactory factory = new ConnectionFactory(brokerUri);

                // Connect to the Broker
                using (_connection = factory.CreateConnection(amqUsername, amqPassword))
                {
                    _connection.Start();
                }

                // Start a session
                using (_session = _connection.CreateSession(AcknowledgementMode.AutoAcknowledge)) { }
            }
            catch (NMSException ex)
            {
                _logger.LogError(ex, "NMS Exception: {message}", ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fatal Exception: {message}", ex.Message);
                CloseBrokerConnection();
            }

        }

        private void CloseBrokerConnection()
        {
            _connection.Close();
            _session.Close();
        }

        /// <summary>
        /// Reads X-Correlation-ID global header and assigns it to global variable _correlationId.
        /// The variable _correlationId will be assigned to AMQ messages.
        /// </summary>
        /// <param name="httpContextAccessor"></param>
        private void AddCorrelationIdHeaderToAMQ(IHttpContextAccessor httpContextAccessor)
        {
            var httpContext = httpContextAccessor.HttpContext;

            if (httpContext != null)
            {
                if (httpContext.Request.Headers.ContainsKey(AppConstants.CORRELATION_ID))
                {
                    _correlationId = httpContext.Request.Headers[AppConstants.CORRELATION_ID].ToArray().First();
                }
            }
        }
    }
}
