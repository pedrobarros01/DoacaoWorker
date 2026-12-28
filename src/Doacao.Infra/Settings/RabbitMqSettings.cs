using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Infra.Settings
{
    public class RabbitMqSettings
    {
        public string Host { get; set; } = string.Empty;
        public string VirtualHost { get; set; } = "/";
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string KeyQueueDonateReceived { get; set; } = string.Empty;
    }
}
