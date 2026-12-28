using Doacao.Application.UseCases.Donate.AddDonate;
using MassTransit;
using Microsoft.Extensions.Logging;
using Ong.Shared.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Infra.Messaging.Consumer;

public class DonateReceivedConsumer : IConsumer<DoacaoRecebidaEvent>
{
    private readonly IAddDonateUseCase _addDonateUseCase;
    private readonly ILogger<DonateReceivedConsumer> _logger;
    public DonateReceivedConsumer(IAddDonateUseCase addDonateUseCase, ILogger<DonateReceivedConsumer> logger)
    {
        _addDonateUseCase = addDonateUseCase;
        _logger = logger;
    }
    public async Task Consume(ConsumeContext<DoacaoRecebidaEvent> context)
    {
        try
        {
            var result = await _addDonateUseCase.Execute(context.Message);
            _logger.LogInformation($"Doação recebida -> Campanha: {result.Campaign.Titulo} - Valor doado: {result.DonateValue}, a campanha tem um total de {result.DonateRaisesTotalValue} acumulado. Usuario: {result.UserId}");
        }
        catch (Exception ex)
        {
            _logger.LogError(message:$"Erro de exceção ao processar doação recebida: {ex.Message}", exception: ex);
            throw;
        }
    }
}
