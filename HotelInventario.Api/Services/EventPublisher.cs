using HotelInventario.Api.Models;

namespace HotelInventario.Api.Services
{
    public interface IEventPublisher
    {
        Task PublicarEvento(Evento evento);
    }

    public class EventPublisher : IEventPublisher
    {
        private readonly ILogger<EventPublisher> _logger;

        public EventPublisher(ILogger<EventPublisher> logger)
        {
            _logger = logger;
        }

        public async Task PublicarEvento(Evento evento)
        {
            // Aquí se puede implementar la publicación a:
            // - Webhooks
            // - SignalR (notificaciones en tiempo real)
            // - RabbitMQ / Kafka
            // - N8N via HTTP

            _logger.LogInformation("Evento publicado: {TipoEvento} - Payload: {Payload}",
                evento.Tipo, evento.Payload);

            await Task.CompletedTask; // Simulación
        }
    }
}