using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Domain.Exception;

public class BusinessException(string message) : global::System.Exception(message)
{
}
