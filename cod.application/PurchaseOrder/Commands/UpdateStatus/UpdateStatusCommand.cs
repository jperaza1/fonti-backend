using cod.application.Features.Base;
using cod.application.Features.Exception;
using cod.application.Interfaces;
using cod.application.Inventory.Services;
using cod.domain.Features;
using cod.domain.Features.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static cod.domain.Features.Enums.DomainEnums;
using ApplicationException = cod.application.Features.Exception.ApplicationException;

namespace cod.application.PurchaseOrder.Commands.UpdateStatus
{
    public class UpdateStatusCommand : BaseCommand, IUpdateStatusCommand
    {
        public const string PriceApprovalKey = "PURCHASE_ORDER_PRICE_APPROVAL";

        private readonly AuthService _authService;
        private readonly IInventoryMovementService _inventory;
        private readonly IWarehouseDirectory _warehouses;
        private readonly IConfigurationService _configurationService;

        public UpdateStatusCommand(
            IRepository repository,
            IExceptionFactory exceptionFactory,
            AuthService authService,
            IInventoryMovementService inventory,
            IWarehouseDirectory warehouses,
            IConfigurationService configurationService) : base(repository, exceptionFactory)
        {
            _authService = authService;
            _inventory = inventory;
            _warehouses = warehouses;
            _configurationService = configurationService;
        }

        public async Task Execute(int id)
        {
            var purchaseOrder = await _repository.QueryActive<domain.Operation.PurchaseOrder>()
                .Where(item => item.Id == id)
                .FirstOrDefaultAsync();

            if (purchaseOrder == null)
                throw new ApplicationException("Orden de compra no existe", "ORDEN COMPRA");

            await ValidateReview(id, purchaseOrder.OrderStatus);

            if (purchaseOrder.OrderStatus == PurchaseOrderStatus.Review)
                await CreateExpenses(purchaseOrder);

            switch (purchaseOrder.OrderStatus)
            {
                case PurchaseOrderStatus.Created:
                    purchaseOrder.OrderStatus = PurchaseOrderStatus.Approved;
                    purchaseOrder.ApprovedAt = Clock.Now;
                    purchaseOrder.ApprovedUser = _authService.User;
                    break;
                case PurchaseOrderStatus.Approved:
                    purchaseOrder.OrderStatus = PurchaseOrderStatus.Processing;
                    purchaseOrder.ProcessingAt = Clock.Now;
                    purchaseOrder.ProcessingUser = _authService.User;
                    break;
                case PurchaseOrderStatus.Processing:
                    purchaseOrder.OrderStatus = PurchaseOrderStatus.Review;
                    purchaseOrder.ReviewedAt = Clock.Now;
                    purchaseOrder.ReviewedUser = _authService.User;
                    break;
                case PurchaseOrderStatus.Review:
                    purchaseOrder.OrderStatus = PurchaseOrderStatus.Completed;
                    purchaseOrder.CompletedAt = Clock.Now;
                    purchaseOrder.CompletedUser = _authService.User;
                    break;
                default:
                    throw new ApplicationException("La orden no puede cambiar de estado", "ORDEN COMPRA");
            }

            if (purchaseOrder.OrderStatus == PurchaseOrderStatus.Review)
            {
                await ReceiveInventory(id, purchaseOrder.Reference);
                await ApplyPriceChange(id);
            }

            _repository.UpdateSync(purchaseOrder);
            _repository.InsertAsync(new domain.General.DataChangeLog
            {
                EntityId = id,
                Entity = "PURCHASE_ORDER",
                Date = Clock.Now,
                Log = "Estado: " + purchaseOrder.OrderStatus.ToString()
            });

            await _repository.CommitAsync();
        }

        private async Task CreateExpenses(domain.Operation.PurchaseOrder purchaseOrder)
        {
            var invoices = await _repository.QueryActive<domain.Operation.ExpenseInvoice>()
                .Where(invoice => invoice.PurchaseOrderId == purchaseOrder.Id)
                .Select(invoice => new
                {
                    invoice.Id,
                    invoice.InvoiceDate,
                    invoice.Total,
                    invoice.Description
                })
                .ToListAsync();

            if (invoices.Count == 0)
                return;

            var invoiceIds = invoices.Select(invoice => invoice.Id).ToList();
            var linked = await _repository.Query<domain.Operation.Expense>()
                .Where(expense => expense.InvoiceId.HasValue && invoiceIds.Contains(expense.InvoiceId.Value))
                .Select(expense => expense.InvoiceId.Value)
                .ToListAsync();

            var pending = invoices.Where(invoice => !linked.Contains(invoice.Id)).ToList();
            if (pending.Count == 0)
                return;

            if (!purchaseOrder.RouteId.HasValue)
                throw new ApplicationException("La orden de compra no tiene una ruta activa", "ORDEN COMPRA");

            var routeId = purchaseOrder.RouteId.Value;
            var routeExists = await _repository.AnyActive<cod.domain.Data.Route>(route => route.Id == routeId);
            if (!routeExists)
                throw new ApplicationException("La orden de compra no tiene una ruta activa", "ORDEN COMPRA");

            var categoryId = await _repository.QueryActive<cod.domain.Data.Category>()
                .Where(category => category.Name.ToLower() == "produccion")
                .Select(category => category.Id)
                .FirstOrDefaultAsync();

            var subCategoryId = categoryId <= 0
                ? 0
                : await _repository.QueryActive<cod.domain.Data.SubCategory>()
                    .Where(subCategory => subCategory.CategoryId == categoryId
                        && subCategory.Name.ToLower() == "compra de suministros")
                    .Select(subCategory => subCategory.Id)
                    .FirstOrDefaultAsync();

            if (categoryId <= 0 || subCategoryId <= 0)
                throw new ApplicationException("No existe la categoría Producción / Compra de suministros", "ORDEN COMPRA");

            var truckId = await _repository.QueryActive<cod.domain.Data.Truck>()
                .Where(truck => truck.RouteId == routeId)
                .OrderBy(truck => truck.Id)
                .Select(truck => (int?)truck.Id)
                .FirstOrDefaultAsync();

            var correlative = await _configurationService.Get<int>("CORRELATIVE_EXPENSE");
            await _configurationService.UpdateConfiguration("CORRELATIVE_EXPENSE", $"{correlative + pending.Count}");
            _repository.CustomTenantId = false;

            foreach (var invoice in pending)
            {
                correlative++;
                _repository.InsertAsync(new domain.Operation.Expense
                {
                    Reference = $"GA{correlative:D6}",
                    InvoiceId = invoice.Id,
                    RouteId = routeId,
                    TruckId = truckId,
                    VendorId = purchaseOrder.VendorId,
                    CategoryId = categoryId,
                    SubCategoryId = subCategoryId,
                    Date = invoice.InvoiceDate.Date.AddHours(12),
                    Total = invoice.Total,
                    IsInvoice = true,
                    Notes = invoice.Description
                });
            }
        }

        private async Task ValidateReview(int id, PurchaseOrderStatus status)
        {
            if (status != PurchaseOrderStatus.Processing && status != PurchaseOrderStatus.Review)
                return;

            var invoices = await _repository.QueryActive<domain.Operation.ExpenseInvoice>()
                .Where(invoice => invoice.PurchaseOrderId == id)
                .Select(invoice => new
                {
                    invoice.DocumentId,
                    invoice.Total
                })
                .ToListAsync();

            if (!invoices.Any())
                throw new ApplicationException("Por favor debe de ingresar por lo menos una factura", "ORDEN COMPRA");

            var hasFile = invoices.All(invoice => invoice.DocumentId.HasValue && invoice.DocumentId > 0);
            if (!hasFile)
                _exceptionFactory.Add("details", "Debe de adjuntar un archivo a la factura para poder continuar");

            var isCompleted = await _repository.QueryActive<domain.Operation.PurchaseOrderDetail>()
                .Where(item => item.PurchaseOrderId == id)
                .AnyAsync(item => item.DetailStatus != DetailStatus.Partially_Received && item.DetailStatus != DetailStatus.Pending);

            if (!isCompleted)
                _exceptionFactory.Add("details", "Por favor completar la recepcion de la orden de compra no se pueden dejar productos marcados como parcialmente recibidos");

            if (!_exceptionFactory.IsValid())
            {
                var messages = string.Join(" ", _exceptionFactory.Exceptions["details"]);
                throw new ApplicationException(messages, "ORDEN COMPRA", _exceptionFactory.Exceptions);
            }

            var totalRecived = await _repository.QueryActive<domain.Operation.PurchaseOrderDetail>()
                .Where(item => item.PurchaseOrderId == id)
                .SumAsync(item => item.TotalRecived);

            totalRecived = Math.Round(totalRecived, 2);
            var invoiceTotal = Math.Round(invoices.Sum(invoice => invoice.Total), 2);

            if (totalRecived != invoiceTotal)
                throw new ApplicationException("Existe una discrepancia entre el monto recibido y las facturas registradas", "ORDEN COMPRA");
        }

        private async Task ReceiveInventory(int id, string reference)
        {
            var lines = await _repository.QueryActive<domain.Operation.PurchaseOrderDetail>()
                .Where(item => item.PurchaseOrderId == id
                    && item.ProductVendorId.HasValue
                    && item.DetailStatus != DetailStatus.Pending
                    && item.DetailStatus != DetailStatus.Out_Of_Stock)
                .Select(item => new
                {
                    item.ProductVendor.ProductId,
                    item.ProductVendor.Unit,
                    item.QuantityRecived,
                    item.CostRecived,
                    item.Cost,
                    Name = item.ProductVendor.Product.Name
                })
                .ToListAsync();

            var warehouse = await _warehouses.Require(WarehouseKind.Principal);

            foreach (var line in lines)
            {
                var units = line.Unit <= 0 ? 1 : line.Unit;
                var quantity = (decimal)line.QuantityRecived * units;
                var packageCost = line.CostRecived > 0 ? line.CostRecived : line.Cost;
                var unitCost = (decimal)packageCost / units;
                await _inventory.ApplyEntry(
                    warehouse.Id,
                    line.ProductId,
                    quantity,
                    Clock.Now,
                    "Recepción de orden " + reference + " (" + line.Name + ")",
                    unitCost);
            }
        }

        private async Task ApplyPriceChange(int id)
        {
            var lines = await _repository.QueryActive<domain.Operation.PurchaseOrderDetail>()
                .Where(item => item.PurchaseOrderId == id && item.ProductVendorId.HasValue)
                .Where(item => item.DetailStatus == DetailStatus.Price_Changed || item.DetailStatus == DetailStatus.Prince_Quantity_Mismatch)
                .Select(item => new
                {
                    ProductVendorId = item.ProductVendorId.Value,
                    item.Cost,
                    item.CostRecived,
                    item.ProductVendor.ProductId,
                    item.ProductVendor.Unit
                })
                .ToListAsync();

            if (!lines.Any())
                return;

            if (await PriceApprovalEnabled())
            {
                var request = new domain.Operation.PriceApproval
                {
                    PurchaseOrderId = id,
                    DatePriceApproval = Clock.Now,
                    Status = PriceApprovalStatus.Pending,
                    Token = Guid.NewGuid().ToString("N"),
                    PriceApprovalDetails = lines.Select(item => new domain.Operation.PriceApprovalDetail
                    {
                        ProductVendorId = item.ProductVendorId,
                        OldCost = (decimal)item.Cost,
                        NewCost = (decimal)item.CostRecived
                    }).ToList()
                };

                foreach (var detail in request.PriceApprovalDetails)
                    _repository.SetAuthValuesToCreate(detail);

                _repository.InsertAsync(request);
                return;
            }

            foreach (var item in lines)
                await VendorPrice.Apply(_repository, item.ProductVendorId, item.ProductId, item.Unit, (decimal)item.CostRecived, "Orden de compra " + id);
        }

        private async Task<bool> PriceApprovalEnabled()
        {
            var configuration = await _repository
                .QueryActive<domain.General.Configuration>(item => item.Key == PriceApprovalKey)
                .Select(item => item.Value)
                .FirstOrDefaultAsync();

            if (configuration == null)
            {
                var exists = await _repository.AnyAsync<domain.General.Configuration>(item => item.Key == PriceApprovalKey);
                if (!exists)
                {
                    _repository.InsertAsync(new domain.General.Configuration
                    {
                        Key = PriceApprovalKey,
                        Value = "false"
                    });
                }

                return false;
            }

            return string.Equals(configuration.Trim(), "true", StringComparison.OrdinalIgnoreCase);
        }
    }

    internal static class VendorPrice
    {
        public static async Task Apply(IRepository repository, int productVendorId, int productId, int unit, decimal newCost, string source)
        {
            var vendorProduct = await repository.Query<domain.Data.ProductVendor>()
                .FirstOrDefaultAsync(item => item.Id == productVendorId);
            if (vendorProduct == null || newCost <= 0)
                return;

            var units = unit <= 0 ? 1 : unit;
            vendorProduct.Cost = newCost;
            vendorProduct.UnitCost = newCost / units;
            repository.UpdateSync(vendorProduct);

            var product = await repository.Query<domain.Data.Product>().FirstOrDefaultAsync(item => item.Id == productId);
            if (product != null)
            {
                product.Cost = vendorProduct.UnitCost;
                repository.UpdateSync(product);
            }

            repository.InsertAsync(new domain.General.DataChangeLog
            {
                Date = Clock.Now,
                Entity = "PRODUCT",
                EntityId = productId,
                Log = source + ". Costo nuevo: " + newCost
            });
        }
    }
}
