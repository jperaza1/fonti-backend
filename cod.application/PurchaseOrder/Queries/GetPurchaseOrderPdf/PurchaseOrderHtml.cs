using cod.application.Features.Extensions;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;

namespace cod.application.PurchaseOrder.Queries.GetPurchaseOrderPdf
{
    public class PurchaseOrderHtml
    {
        public static string Build(PurchaseOrderPdfModel model)
        {
            string Text(string value) =>
                string.IsNullOrWhiteSpace(value) ? "&mdash;" : WebUtility.HtmlEncode(value);

            var rows = new StringBuilder();
            foreach (var line in model.Lines)
            {
                rows.Append("<tr><td>").Append(Text(line.Product)).Append("</td>");
                if (!model.HideCost)
                {
                    rows.Append("<td class=\"num\">").Append(line.Cost.ToCurrency()).Append("</td>");
                }
                rows.Append("<td class=\"num\">").Append(line.Quantity.ToString("0.##")).Append("</td>");
                if (!model.HideCost)
                {
                    rows.Append("<td class=\"num\">").Append(line.SubTotal.ToCurrency()).Append("</td>")
                        .Append("<td class=\"num\">").Append(line.Tax.ToCurrency()).Append("</td>")
                        .Append("<td class=\"num\">").Append(line.Discount.ToCurrency()).Append("</td>")
                        .Append("<td class=\"num\">").Append(line.Total.ToCurrency()).Append("</td>");
                }
                rows.Append("</tr>");
            }

            var headers = model.HideCost
                ? "<th>Producto</th><th class=\"num\">Pedido</th>"
                : "<th>Producto</th><th class=\"num\">Costo</th><th class=\"num\">Pedido</th><th class=\"num\">SubTotal</th><th class=\"num\">Impuesto</th><th class=\"num\">Descuento</th><th class=\"num\">Total</th>";

            var total = model.HideCost
                ? ""
                : "<table class=\"totals\"><tr><td class=\"total-label\">TOTAL</td><td class=\"num total-value\">"
                  + model.Total.ToCurrency()
                  + "</td></tr></table>";

            string Plain(string value) => WebUtility.HtmlEncode(value ?? "");

            var logo = string.IsNullOrWhiteSpace(model.Logo)
                ? ""
                : "<td class=\"header-logo\"><img src=\"" + model.Logo.Replace("\"", "") + "\" alt=\"\" /></td>";

            var contact = string.Join("  ·  ", new[] { model.PhoneNumber, model.Email }
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Select(Plain));

            var invoiceType = string.IsNullOrWhiteSpace(model.InvoiceType)
                ? ""
                : "<div class=\"doc-type\">" + Plain(model.InvoiceType) + "</div>";

            return @"<!DOCTYPE html>
<html lang=""es"">
<head>
<meta charset=""UTF-8"">
<title>Orden de Compra</title>
<style>
    * { margin: 0; padding: 0; box-sizing: border-box; }
    body {
        font-family: Arial, Helvetica, sans-serif;
        font-size: 12px;
        color: #12304A;
        -webkit-print-color-adjust: exact;
        print-color-adjust: exact;
    }
    table.header { width: 100%; border-collapse: collapse; }
    table.header td { vertical-align: middle; }
    .header-logo { width: 120px; vertical-align: middle; padding-right: 14px; }
    .header-logo img { width: 110px; height: auto; max-height: 110px; }
    .header-left { width: 62%; padding-right: 12px; vertical-align: middle; }
    .header-right { width: 38%; text-align: right; vertical-align: middle; }
    .company-name { font-size: 16px; font-weight: 700; text-transform: uppercase; line-height: 1.4; }
    .muted { color: #444; font-size: 11px; line-height: 1.5; }
    .doc-title { font-size: 16px; font-weight: 700; text-transform: uppercase; line-height: 1.4; }
    .doc-type { font-size: 11px; font-weight: 700; text-transform: uppercase; line-height: 1.5; }
    .doc-number { font-size: 11px; font-weight: 700; line-height: 1.5; }
    .rule { border: none; border-top: 1px solid #111; margin: 10px 0 14px 0; }
    .info { display: table; width: 100%; margin: 0 0 18px 0; }
    .info-left, .info-right { display: table-cell; width: 50%; vertical-align: top; }
    .info-right { text-align: right; }
    .info-item { margin-bottom: 7px; }
    .label { font-weight: 700; color: #0E4C9A; }
    table.lines { width: 100%; border-collapse: collapse; margin-bottom: 16px; }
    table.lines th {
        background: #0E4C9A;
        color: #ffffff;
        text-align: left;
        padding: 8px 10px;
        font-size: 11px;
        letter-spacing: 0.3px;
    }
    table.lines td {
        padding: 8px 10px;
        border-bottom: 1px solid #D6E8F2;
    }
    table.lines tr:nth-child(even) td { background: #E8F6FC; }
    .num { text-align: right; }
    table.totals { width: 280px; margin-left: auto; border-collapse: collapse; }
    table.totals td { padding: 10px 12px; }
    .total-label {
        background: #0E4C9A;
        color: #ffffff;
        font-weight: 700;
        letter-spacing: 1px;
    }
    .total-value {
        background: #E8F6FC;
        color: #0E4C9A;
        font-weight: 700;
        font-size: 14px;
        border: 2px solid #2EC6F0;
    }
</style>
</head>
<body>
    <table class=""header"">
        <tr>
            " + logo + @"
            <td class=""header-left"">
                <div class=""company-name"">" + Plain(model.CompanyName) + @"</div>
                <div class=""muted"">" + Plain(model.Address) + @"</div>
                <div class=""muted"">" + contact + @"</div>
                <div class=""muted"">RTN " + Plain(model.CompanyRtn) + @"</div>
            </td>
            <td class=""header-right"">
                <div class=""doc-title"">ORDEN DE COMPRA</div>
                " + invoiceType + @"
                <div class=""doc-number"">" + Plain(model.Reference) + @"</div>
                <div class=""muted"">Fecha " + Plain(model.Date) + @"</div>
            </td>
        </tr>
    </table>
    <hr class=""rule"" />
    <div class=""info"">
        <div class=""info-left"">
            <div class=""info-item""><span class=""label"">Orden de compra No.:</span> " + Text(model.Reference) + @"</div>
            <div class=""info-item""><span class=""label"">Fecha:</span> " + model.Date + @"</div>
        </div>
        <div class=""info-right"">
            <div class=""info-item""><span class=""label"">Proveedor:</span> " + Text(model.Vendor) + @"</div>
            <div class=""info-item""><span class=""label"">Ruta:</span> " + Text(model.Route) + @"</div>
            <div class=""info-item""><span class=""label"">Tipo de factura:</span> " + Text(model.InvoiceType) + @"</div>
        </div>
    </div>
    <table class=""lines"">
        <tr>" + headers + @"</tr>
        " + rows + @"
    </table>
    " + total + @"
</body>
</html>";
        }
    }

    public class PurchaseOrderPdfModel
    {
        public string Logo { get; set; }
        public string CompanyName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string CompanyRtn { get; set; }
        public string Reference { get; set; }
        public string Date { get; set; }
        public string Vendor { get; set; }
        public string Route { get; set; }
        public string InvoiceType { get; set; }
        public double Total { get; set; }
        public bool HideCost { get; set; }
        public List<PurchaseOrderPdfLine> Lines { get; set; }
    }

    public class PurchaseOrderPdfLine
    {
        public string Product { get; set; }
        public double Quantity { get; set; }
        public double Cost { get; set; }
        public double SubTotal { get; set; }
        public double Tax { get; set; }
        public double Discount { get; set; }
        public double Total { get; set; }
    }
}
