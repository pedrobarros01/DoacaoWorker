using Doacao.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Domain.Views;

public record ProcessResponseWorker(Campanha Campaign, Guid ExternalDonateId, decimal DonateValue, decimal DonateRaisesTotalValue, Guid UserId);
