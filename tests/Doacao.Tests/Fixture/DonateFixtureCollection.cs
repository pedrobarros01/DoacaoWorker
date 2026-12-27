using CommonTestUtilities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Tests.Fixture;

[CollectionDefinition("DonateFixtureCollection")]
public class DonateFixtureCollection : ICollectionFixture<DoacaoBuilder>
{
}
