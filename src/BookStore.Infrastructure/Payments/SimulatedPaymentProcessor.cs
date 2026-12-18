using System.Text.RegularExpressions;
using BookStore.Application.Common.Interfaces;

namespace BookStore.Infrastructure.Payments;

public sealed class SimulatedPaymentProcessor : IPaymentProcessor
{
    public PaymentChargeResult Charge(PaymentChargeRequest request)
    {
        var digits = Regex.Replace(request.CardNumber ?? string.Empty, @"\D", "");
        if (digits.Length is < 13 or > 19)
            return Fail("Enter a valid card number.");

        if (!int.TryParse(request.ExpiryMonth, out var month) || month is < 1 or > 12)
            return Fail("Enter a valid expiry month (01-12).");

        if (!int.TryParse(request.ExpiryYear, out var year))
            return Fail("Enter a valid expiry year.");

        if (year < 100) year += 2000;
        var expiry = new DateTime(year, month, DateTime.DaysInMonth(year, month), 23, 59, 59, DateTimeKind.Utc);
        if (expiry < DateTime.UtcNow)
            return Fail("Card is expired.");

        var cvc = Regex.Replace(request.Cvc ?? string.Empty, @"\D", "");
        if (cvc.Length is < 3 or > 4)
            return Fail("Enter a valid CVC.");

        if (digits.EndsWith("0000", StringComparison.Ordinal))
            return Fail("Payment declined. Use a different card (demo: avoid numbers ending in 0000).");

        if (request.Amount <= 0)
            return Fail("Invalid charge amount.");

        return new PaymentChargeResult
        {
            Success = true,
            Reference = $"pay_{Guid.NewGuid():N}"[..20],
            CardLast4 = digits[^4..]
        };
    }

    private static PaymentChargeResult Fail(string error) => new() { Success = false, Error = error };
}
