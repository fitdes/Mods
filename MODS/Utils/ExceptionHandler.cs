using Microsoft.Extensions.Logging;
using System;

namespace MODS.Utils
{
    /// <summary>
    /// Global exception handler utility for consistent error handling and logging
    /// </summary>
    public static class ExceptionHandler
    {
        /// <summary>
        /// Execute an action with proper exception handling and logging
        /// </summary>
        public static bool TryExecute(Action action, ILogger logger, string operationName)
        {
            try
            {
                action();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error executing {OperationName}", operationName);
                return false;
            }
        }

        /// <summary>
        /// Execute a function with proper exception handling and logging
        /// </summary>
        public static (bool Success, T? Result) TryExecute<T>(Func<T> func, ILogger logger, string operationName)
        {
            try
            {
                var result = func();
                return (true, result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error executing {OperationName}", operationName);
                return (false, default);
            }
        }

        /// <summary>
        /// Log and handle database-related exceptions
        /// </summary>
        public static void LogDatabaseException(Exception ex, ILogger logger, string operation)
        {
            logger.LogError(ex, 
                "Database error during {Operation}. Error: {Message}", 
                operation, 
                ex.Message);
            
            // Log inner exception if present
            if (ex.InnerException != null)
            {
                logger.LogError(ex.InnerException, 
                    "Inner exception: {InnerMessage}", 
                    ex.InnerException.Message);
            }
        }

        /// <summary>
        /// Log validation errors
        /// </summary>
        public static void LogValidationError(ILogger logger, string field, string error)
        {
            logger.LogWarning("Validation error for {Field}: {Error}", field, error);
        }
    }
}
