using Bogus;
using Doacao.Domain.Entities;
using Doacao.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommonTestUtilities.Entities;

public class CampanhaBuilder
{

    public Campanha Build(CampanhaStatus status = CampanhaStatus.Ativa, decimal valorArrecadado = 0)
    {
        var campanha = Build();
        campanha.Status = status;
        campanha.ValorTotalArrecadado = valorArrecadado;
        return campanha;
    }

    private Campanha Build()
    {
        var campaign = new Faker<Campanha>("pt_BR")
             .RuleFor(p => p.Id, faker => faker.Random.Long(1, 100000))
            .RuleFor(p => p.ExternalId, faker => faker.Random.Guid())
            .RuleFor(p => p.Descricao, faker => faker.Random.Word())
            .RuleFor(p => p.Titulo, faker => faker.Random.Word())
            .RuleFor(p => p.DataInicio, faker => faker.Date.Recent())
            .RuleFor(p => p.DataFim, faker => faker.Date.Recent(6))
            .RuleFor(p => p.MetaFinanceira, faker => faker.Random.Decimal(10.50m, 500.75m));
        return campaign;
    }
}
