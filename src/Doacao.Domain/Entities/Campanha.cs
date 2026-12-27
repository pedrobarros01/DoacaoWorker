using Doacao.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Domain.Entities;

public class Campanha : BaseEntity
{
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public decimal MetaFinanceira { get; set; }
    public decimal ValorTotalArrecadado { get; set; } = 0.00m;
    public IList<DoacaoProcessada> Doacoes { get; set; } = [];
    public CampanhaStatus Status { get; set; }
    public Campanha()
    {
        
    }

    public void UpdateValorTotalArrecadado(decimal novoValor)
    {
        throw new NotImplementedException();
    }
}
