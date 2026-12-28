using Bogus;
using Doacao.Domain.Entities;
using Doacao.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommonTestUtilities.Entities;

public class DoacaoBuilder
{

    public DoacaoProcessada Build(decimal? ValorDoacao = null, Guid? ExternalId = null)
    {
        var donate = Build();
        if(ValorDoacao.HasValue)
            donate.ValorDoacao = ValorDoacao.Value;
        if(ExternalId.HasValue)
            donate.ExternalId = ExternalId.Value;
        return donate;
    }

    private DoacaoProcessada Build()
    {
        var doacao = new Faker<DoacaoProcessada>("pt_BR")
             .RuleFor(p => p.Id, faker => faker.Random.Long(1, 100000))
            .RuleFor(p => p.ExternalId, faker => faker.Random.Guid())
            .RuleFor(p => p.IdUsuario, faker => faker.Random.Guid())
            .RuleFor(p => p.ProcessadoEm, faker => faker.Date.Recent())
            .RuleFor(p => p.ValorDoacao, faker => faker.Random.Decimal(10.50m, 500.75m));
        return doacao;
    }
}
