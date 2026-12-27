using Doacao.Domain.Enum;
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

    public void Create()
    {
        throw new NotImplementedException();
    }
}
