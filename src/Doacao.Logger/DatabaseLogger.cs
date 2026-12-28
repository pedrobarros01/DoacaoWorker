using Doacao.Domain.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace Doacao.Logger;

public class DatabaseLogger : ILogger
{
    private readonly Channel<Log> _channel;
    private readonly string _category;

    public DatabaseLogger(Channel<Log> channel, string category)
    {
        _channel = channel;
        _category = category;
    }

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull
    {
        return null;
    }

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        Console.WriteLine(logLevel);
        if (logLevel == LogLevel.Error)
        {
            var message = GetAllExceptionMessages(exception);
            _channel.Writer.TryWrite(new Log(logLevel.ToString(), _category, formatter(state, exception) + $"\n Essas são as mensagens das exceções: {message}", exception?.ToString()));
        }
        Console.WriteLine(formatter(state, exception));
    }

    private string GetAllExceptionMessages(Exception? exception)
    {
        var messages = new StringBuilder();
        var currentException = exception;

        while (currentException != null)
        {
            messages.AppendLine(currentException.Message);
            currentException = currentException.InnerException;
        }

        return messages.ToString();
    }
}