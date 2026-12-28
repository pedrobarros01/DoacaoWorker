using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Infra.Settings;

public class DoacaoSettings
{
    public ConnectionStrings ConnectionStrings { get; set; } = new();
    public bool ApplyCampaignMigration { get; set; } = true;
    public RabbitMqSettings RabbitMqSettings { get; set; }
}
