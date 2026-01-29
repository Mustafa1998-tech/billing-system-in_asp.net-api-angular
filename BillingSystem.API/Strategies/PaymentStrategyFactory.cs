using BillingSystem.API.Models;

namespace BillingSystem.API.Strategies;

public interface IPaymentStrategyFactory
{
    IPaymentStrategy GetStrategy(string paymentMethod);
    IEnumerable<IPaymentStrategy> GetAllStrategies();
}

public class PaymentStrategyFactory : IPaymentStrategyFactory
{
    private readonly Dictionary<string, IPaymentStrategy> _strategies;
    private readonly ILogger<PaymentStrategyFactory> _logger;

    public PaymentStrategyFactory(IServiceProvider serviceProvider, ILogger<PaymentStrategyFactory> logger)
    {
        _logger = logger;
        _strategies = new Dictionary<string, IPaymentStrategy>(StringComparer.OrdinalIgnoreCase);
        
        // Register strategies
        RegisterStrategy("Mock", new MockPaymentStrategy());
        RegisterStrategy("Stripe", new StripePaymentStrategy(serviceProvider.GetRequiredService<ILogger<StripePaymentStrategy>>()));
    }

    private void RegisterStrategy(string name, IPaymentStrategy strategy)
    {
        _strategies[name] = strategy;
        _logger.LogInformation($"Registered payment strategy: {strategy.Name}");
    }

    public IPaymentStrategy GetStrategy(string paymentMethod)
    {
        if (string.IsNullOrWhiteSpace(paymentMethod))
        {
            _logger.LogWarning("Payment method is null or empty, returning default Mock strategy");
            return _strategies["Mock"];
        }

        if (_strategies.TryGetValue(paymentMethod, out var strategy))
        {
            _logger.LogInformation($"Using payment strategy: {strategy.Name}");
            return strategy;
        }

        _logger.LogWarning($"Payment strategy '{paymentMethod}' not found, falling back to Mock strategy");
        return _strategies["Mock"];
    }

    public IEnumerable<IPaymentStrategy> GetAllStrategies()
    {
        return _strategies.Values;
    }
}
