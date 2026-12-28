using Doacao.Domain.Enum;
using Doacao.Domain.Exception;
using Doacao.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Domain.Entities;

public class DoacaoProcessada : BaseEntity
{
    public DateTime ProcessadoEm { get; set; }
    public decimal ValorDoacao { get; set; }
    public long CampanhaId { get; set; }
    public Campanha Campanha { get; set; } = default!;
    public Guid IdUsuario { get; set; }
    public DoacaoProcessada()
    {
        
    }
    public DoacaoProcessada(decimal ValorDoacao, Guid IdUsuario)
    {
        base.CreateBaseEntity();
        AssertionConcern.AssertTrue(ValorDoacao <= 0, "O valor da doação deve ser maior que zero.");
        AssertionConcern.AssertTrue(IdUsuario == Guid.Empty, "O Id do usuário não pode ser vazio.");
        this.ValorDoacao = ValorDoacao;
        this.IdUsuario = IdUsuario;
        this.ProcessadoEm = DateTime.UtcNow;
    }
    public DoacaoProcessada(decimal ValorDoacao, Guid IdUsuario, Campanha Campanha)
    {
        base.CreateBaseEntity();
        AssertionConcern.AssertTrue(ValorDoacao <= 0, "O valor da doação deve ser maior que zero.");
        AssertionConcern.AssertTrue(IdUsuario == Guid.Empty, "O Id do usuário não pode ser vazio.");
        this.ValorDoacao = ValorDoacao;
        this.IdUsuario = IdUsuario;
        this.Campanha = Campanha;
        this.ProcessadoEm = DateTime.UtcNow;
    }

    
}
