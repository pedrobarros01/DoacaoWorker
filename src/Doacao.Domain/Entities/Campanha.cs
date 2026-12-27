using Doacao.Domain.Enum;
using Doacao.Domain.Exception;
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
        if(novoValor <= 0)
        {
            throw new ArgumentException("O valor da doação não pode ser 0 ou negativo.");
        }

        ValorTotalArrecadado += novoValor;
    }

    public void AddDonate(DoacaoProcessada? donate)
    {
        if(donate == null)
        {
            throw new BusinessException("A doação não pode ser nula.");
        }

        Doacoes.Add(donate);
    }
}
