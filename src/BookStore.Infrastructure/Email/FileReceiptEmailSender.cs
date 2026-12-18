using System.Net;
using System.Text;
using BookStore.Application.Common.Interfaces;

namespace BookStore.Infrastructure.Email;

public sealed class FileReceiptEmailSender : IReceiptEmailSender
{
    private readonly string _folder;

    public FileReceiptEmailSender()
    {
        _folder = Path.Combine(AppContext.BaseDirectory, "App_Data", "receipts");
        Directory.CreateDirectory(_folder);
    }

    public async Task<ReceiptEmailResult> SendAsync(ReceiptEmailRequest request, CancellationToken ct = default)
    {
        var order = request.Order;
        var fileName = $"receipt-{order.Id:N}.html";
        var path = Path.Combine(_folder, fileName);

        var sb = new StringBuilder();
        sb.Append("<!DOCTYPE html><html><head><meta charset=\"utf-8\"/><title>BookStore receipt</title></head><body>");
        sb.Append($"<h1>Thanks for your order, {WebUtility.HtmlEncode(request.ToName)}</h1>");
        sb.Append($"<p>Order <strong>{order.Id}</strong> · {order.CreatedAtUtc:u} UTC</p>");
        sb.Append($"<p>Total: <strong>${order.TotalAmount:0.00}</strong> · Payment: {WebUtility.HtmlEncode(order.PaymentStatus)}");
        if (!string.IsNullOrWhiteSpace(order.CardLast4))
            sb.Append($" · Card ending {WebUtility.HtmlEncode(order.CardLast4)}");
        sb.Append("</p>");
        sb.Append("<h2>Ship to</h2><p>");
        sb.Append(WebUtility.HtmlEncode(order.ShipName)).Append("<br/>");
        sb.Append(WebUtility.HtmlEncode(order.ShipLine1)).Append("<br/>");
        if (!string.IsNullOrWhiteSpace(order.ShipLine2))
            sb.Append(WebUtility.HtmlEncode(order.ShipLine2)).Append("<br/>");
        sb.Append(WebUtility.HtmlEncode($"{order.ShipCity}, {order.ShipState} {order.ShipPostalCode}")).Append("<br/>");
        sb.Append(WebUtility.HtmlEncode(order.ShipCountry));
        sb.Append("</p><h2>Items</h2><ul>");
        foreach (var item in order.Items)
        {
            sb.Append("<li>")
              .Append(WebUtility.HtmlEncode(item.Title))
              .Append($" × {item.Quantity} · ${item.UnitPrice:0.00}")
              .Append("</li>");
        }
        sb.Append("</ul>");
        sb.Append($"<p><em>Demo receipt for {WebUtility.HtmlEncode(request.ToEmail)}. Saved locally (no SMTP).</em></p>");
        sb.Append("</body></html>");

        await File.WriteAllTextAsync(path, sb.ToString(), Encoding.UTF8, ct);
        return new ReceiptEmailResult { Sent = true, Path = path };
    }
}