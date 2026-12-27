using Doacao.Domain.Exception;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Domain.Shared;

public static class AssertionConcern
{
    public static void AssertTrue(bool condition, string message)
    {
        if (condition)
            throw new BusinessException(message);
    }

    public static void AssertNotEmpty(string value, string message)
    {
        if (string.IsNullOrWhiteSpace(value) || string.IsNullOrEmpty(value))
            throw new BusinessException(message);
    }

    public static void AssertLength(string value, int min, int max, string message)
    {
        if (value.Length < min || value.Length > max)
            throw new BusinessException(message);
    }
}
