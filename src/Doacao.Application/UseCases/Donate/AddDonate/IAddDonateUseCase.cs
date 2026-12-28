using Doacao.Domain.Views;
using Ong.Shared.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Application.UseCases.Donate.AddDonate;

public interface IAddDonateUseCase
{
    Task<ProcessResponseWorker> Execute(DoacaoRecebidaEvent @event);
}
