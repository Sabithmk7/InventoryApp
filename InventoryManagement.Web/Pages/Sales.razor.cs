using InventoryManagement.Shared.Models.DTOs;
using InventoryManagement.Web.Services.Interfaces;
using InventoryManagement.Web.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace InventoryManagement.Web.Pages
{
    public partial class Sales
    {
        [Inject] private ISalesApi SalesApi { get; set; } = default!;
        [Inject] private IProductApi ProductApi { get; set; } = default!;
        [Inject] private ISettingsApi SettingsApi { get; set; } = default!;
        [Inject] private ISnackbar Snackbar { get; set; } = default!;
        [Inject] private IDialogService DialogService { get; set; } = default!;

        private InvoiceDto Model { get; set; } = new();
        private MudForm _form = default!;
        private bool _formIsValid;
        private bool _isSaving;
        private MudTabs _tabs = default!;
        private MudTable<InvoiceListDto> _table = default!;
        private string? _searchString;
        private CancellationTokenSource? _searchCts;
        private int _activeTabIndex;
        private bool _isDialogOpen;

        // Navigation References
        private MudDatePicker txtInvoiceDate = default!;
        private MudTextField<string> txtCustomer = default!;
        private Dictionary<InvoiceItemDto, MudTextField<string>> _productTextFields = new();
        private Dictionary<InvoiceItemDto, MudNumericField<decimal>> _qtyFields = new();
        private Dictionary<InvoiceItemDto, MudNumericField<decimal>> _rateFields = new();

        protected override async Task OnInitializedAsync()
        {
            await ResetForm();
        }

        private async Task ResetForm()
        {
            Model = new InvoiceDto
            {
                InvoiceDate = DateTime.Now,
                InvoiceNumber = "",
                TaxMode = "Exc Tax",
                AdditionalDiscountPercentage = 0,
                AdditionalDiscountAmount = 0,
                Items = new List<InvoiceItemDto>()
            };
            await LoadNextInvoiceNumber();
            AddNewRow();
            StateHasChanged();
        }

        private async Task LoadNextInvoiceNumber()
        {
            try
            {
                var response = await SettingsApi.GetNumberingSetupsAsync();
                if (response.Success)
                {
                    var setup = response.Data.FirstOrDefault(s => s.DocumentType == "Invoice");
                    if (setup != null)
                    {
                        Model.InvoiceNumber = $"{setup.Prefix}{setup.Separator}{setup.CurrentNumber.ToString().PadLeft(setup.Padding, '0')}{setup.Suffix}";
                    }
                }
            }
            catch { /* Ignore error */ }
        }

        private async Task OnProductSelectedForRow(CombinationDto combination, InvoiceItemDto item)
        {
            if (combination != null)
            {
                item.ProductCombinationId = combination.Id ?? Guid.Empty;
                item.ProductName = combination.DisplayName;
                item.SKU = combination.SKU;
                item.Rate = combination.SellingPrice; // Use SellingPrice for Sales
                CalculateItemTotal(item);

                await Task.Delay(100);
                if (_qtyFields.TryGetValue(item, out var qtyField))
                {
                    await qtyField.FocusAsync();
                    await Task.Delay(50);
                    await qtyField.SelectAsync();
                }
            }
        }

        private async Task OpenSearchDialogForRow(InvoiceItemDto item, string initialSearch = "")
        {
            if (_isDialogOpen) return;
            _isDialogOpen = true;

            try
            {
                var parameters = new DialogParameters { { "InitialSearchText", initialSearch } };
                var options = new DialogOptions { MaxWidth = MaxWidth.Medium, FullWidth = true, CloseButton = true };
                var dialog = await DialogService.ShowAsync<ProductSelectionDialog>("Select Product", parameters, options);
                var result = await dialog.Result;

                if (result != null && !result.Canceled && result.Data is CombinationDto combination)
                {
                    await OnProductSelectedForRow(combination, item);
                }
            }
            finally
            {
                _isDialogOpen = false;
            }
        }

        private void CalculateItemTotal(InvoiceItemDto item)
        {
            var gross = item.Quantity * item.Rate;
            item.DiscountAmount = gross * (item.DiscountPercentage / 100);
            var afterDiscount = gross - item.DiscountAmount;
            item.TaxAmount = afterDiscount * (item.TaxPercentage / 100);
            item.Total = afterDiscount + item.TaxAmount;
            CalculateTotals();
        }

        private void OnDiscountAmountChanged(InvoiceItemDto item)
        {
            var gross = item.Quantity * item.Rate;
            if (gross > 0)
            {
                item.DiscountPercentage = (item.DiscountAmount / gross) * 100;
            }
            CalculateItemTotal(item);
        }

        private void OnTaxAmountChanged(InvoiceItemDto item)
        {
            var gross = item.Quantity * item.Rate;
            var afterDiscount = gross - item.DiscountAmount;
            if (afterDiscount > 0)
            {
                item.TaxPercentage = (item.TaxAmount / afterDiscount) * 100;
            }
            CalculateItemTotal(item);
        }

        private async Task Keydown(KeyboardEventArgs e, InvoiceItemDto item, int fieldId)
        {
            if (e.Key == "Enter" || e.Key == "ArrowDown")
            {
                await DownFocusMethod(item, fieldId);
            }
            else if (e.Key == "ArrowUp")
            {
                await UpFocusMethod(item, fieldId);
            }
        }

        private async Task DownFocusMethod(InvoiceItemDto item, int fieldId)
        {
            if (fieldId == 1) // Product
            {
                await OpenSearchDialogForRow(item, item.ProductName);
            }
            else if (fieldId == 2) // Qty
            {
                if (_rateFields.TryGetValue(item, out var rateField))
                {
                    await rateField.FocusAsync();
                    await Task.Delay(50);
                    await rateField.SelectAsync();
                }
            }
            else if (fieldId == 3) // Rate
            {
                AddNewRow();
                await Task.Delay(100);
                var newItem = Model.Items.LastOrDefault();
                if (newItem != null && _productTextFields.TryGetValue(newItem, out var nextField))
                {
                    await nextField.FocusAsync();
                    await Task.Delay(50);
                    await nextField.SelectAsync();
                }
            }
        }

        private async Task UpFocusMethod(InvoiceItemDto item, int fieldId)
        {
            if (fieldId == 1) // Product
            {
                var index = Model.Items.IndexOf(item);
                if (index > 0)
                {
                    var prevItem = Model.Items[index - 1];
                    if (_rateFields.TryGetValue(prevItem, out var rateField))
                    {
                        await rateField.FocusAsync();
                        await Task.Delay(50);
                        await rateField.SelectAsync();
                    }
                }
                else
                {
                    await txtCustomer.FocusAsync();
                }
            }
            else if (fieldId == 2) // Qty
            {
                if (_productTextFields.TryGetValue(item, out var nextField))
                {
                    await nextField.FocusAsync();
                    await Task.Delay(50);
                    await nextField.SelectAsync();
                }
            }
            else if (fieldId == 3) // Rate
            {
                if (_qtyFields.TryGetValue(item, out var qtyField))
                {
                    await qtyField.FocusAsync();
                    await Task.Delay(50);
                    await qtyField.SelectAsync();
                }
            }
        }

        private void OnAdditionalDiscountAmountChanged()
        {
            var totalAfterItemDiscounts = Model.Items.Sum(i => i.Total);
            if (totalAfterItemDiscounts > 0)
            {
                Model.AdditionalDiscountPercentage = (Model.AdditionalDiscountAmount / totalAfterItemDiscounts) * 100;
            }
            CalculateTotals();
        }

        private void AddNewRow()
        {
            var lastItem = Model.Items.LastOrDefault();
            if (lastItem != null && (lastItem.ProductCombinationId == Guid.Empty || lastItem.Quantity <= 0 || lastItem.Rate <= 0))
            {
                if (lastItem.ProductCombinationId == Guid.Empty)
                    Snackbar.Add("Please select a product first.", Severity.Warning);
                else if (lastItem.Quantity <= 0)
                    Snackbar.Add("Quantity must be greater than zero.", Severity.Warning);
                else if (lastItem.Rate <= 0)
                    Snackbar.Add("Rate must be greater than zero.", Severity.Warning);
                return;
            }
            var newItem = new InvoiceItemDto();
            Model.Items.Add(newItem);
            _productTextFields[newItem] = default!;
            _qtyFields[newItem] = default!;
            _rateFields[newItem] = default!;
            StateHasChanged();
        }

        private void RemoveItem(InvoiceItemDto item)
        {
            Model.Items.Remove(item);
            _productTextFields.Remove(item);
            _qtyFields.Remove(item);
            _rateFields.Remove(item);
            CalculateTotals();
        }

        private void CalculateTotals()
        {
            Model.GrossAmount = Model.Items.Sum(i => i.Quantity * i.Rate);
            var totalAfterItemDiscounts = Model.Items.Sum(i => i.Total);

            if (Model.AdditionalDiscountPercentage > 0)
            {
                Model.AdditionalDiscountAmount = totalAfterItemDiscounts * (Model.AdditionalDiscountPercentage / 100);
            }

            Model.DiscountAmount = Model.Items.Sum(i => i.DiscountAmount);
            var billDiscount = Model.AdditionalDiscountAmount;
            var baseAmount = totalAfterItemDiscounts - billDiscount;

            if (Model.TaxMode == "Inc Tax")
            {
                Model.TaxAmount = Model.Items.Sum(i => i.TaxAmount);
                Model.NetAmount = baseAmount;
            }
            else if (Model.TaxMode == "Round Off")
            {
                Model.TaxAmount = Model.Items.Sum(i => i.TaxAmount);
                var rawNet = baseAmount;
                Model.NetAmount = Math.Round(rawNet, 0);
                Model.RoundOff = Model.NetAmount - rawNet;
            }
            else // Exc Tax
            {
                Model.TaxAmount = Model.Items.Sum(i => i.TaxAmount);
                Model.NetAmount = baseAmount;
            }

            StateHasChanged();
        }

        private async Task SaveSale()
        {
            await _form.Validate();
            if (!_formIsValid) return;

            var validItems = Model.Items.Where(i => i.ProductCombinationId != Guid.Empty).ToList();
            if (!validItems.Any())
            {
                Snackbar.Add("Please add at least one item with a selected product.", Severity.Error);
                return;
            }

            if (validItems.Any(i => i.Quantity <= 0))
            {
                Snackbar.Add("All items must have a quantity greater than zero.", Severity.Error);
                return;
            }

            if (validItems.Any(i => i.Rate <= 0))
            {
                Snackbar.Add("All items must have a rate greater than zero.", Severity.Error);
                return;
            }

            _isSaving = true;
            var originalItems = Model.Items;
            try
            {
                Model.Items = validItems;
                var response = await SalesApi.SaveOrUpdateInvoiceAsync(Model);
                if (response.Success)
                {
                    Snackbar.Add("Sale saved successfully!", Severity.Success);
                    await ResetForm();
                    if (_table != null) await _table.ReloadServerData();
                }
                else
                {
                    Model.Items = originalItems;
                    Snackbar.Add(response.Message, Severity.Error);
                }
            }
            catch (Exception ex)
            {
                Model.Items = originalItems;
                Snackbar.Add($"Error: {ex.Message}", Severity.Error);
            }
            finally
            {
                _isSaving = false;
            }
        }

        private async Task<TableData<InvoiceListDto>> ServerReload(TableState state, CancellationToken token)
        {
            var response = await SalesApi.GetInvoicesAsync(state.Page + 1, state.PageSize, _searchString);
            if (response.Success)
            {
                return new TableData<InvoiceListDto>
                {
                    TotalItems = response.Data.TotalCount,
                    Items = response.Data.Items
                };
            }
            return new TableData<InvoiceListDto>();
        }

        private async Task OnSearch(string text)
        {
            _searchString = text;
            _searchCts?.Cancel();
            _searchCts = new CancellationTokenSource();
            var token = _searchCts.Token;

            try
            {
                await Task.Delay(500, token);
                if (_table != null)
                    await _table.ReloadServerData();
            }
            catch (TaskCanceledException) { }
        }

        private async Task OnView(InvoiceListDto invoice)
        {
            await OnEdit(invoice);
        }

        private async Task OnEdit(InvoiceListDto invoice)
        {
            try
            {
                var response = await SalesApi.GetInvoiceByIdAsync(invoice.Id);
                if (response.Success && response.Data != null)
                {
                    Model = response.Data;
                    _activeTabIndex = 0;
                    StateHasChanged();
                }
            }
            catch (Exception ex)
            {
                Snackbar.Add($"Error: {ex.Message}", Severity.Error);
            }
        }

        private async Task OnDelete(InvoiceListDto invoice)
        {
            var parameters = new DialogParameters {
                { "ContentText", $"Are you sure you want to delete invoice {invoice.InvoiceNumber}?" },
                { "ButtonText", "Delete" },
                { "Color", Color.Error }
            };

            var options = new DialogOptions() { CloseButton = true, MaxWidth = MaxWidth.ExtraSmall };

            var dialog = await DialogService.ShowAsync<ConfirmationDialog>("Confirm Delete", parameters, options);
            var result = await dialog.Result;

            if (!result.Canceled)
            {
                try
                {
                    var response = await SalesApi.DeleteInvoiceAsync(invoice.Id);
                    if (response.Success)
                    {
                        Snackbar.Add("Invoice deleted successfully!", Severity.Success);
                        if (_table != null) await _table.ReloadServerData();
                    }
                    else
                    {
                        Snackbar.Add(response.Message, Severity.Error);
                    }
                }
                catch (Exception ex)
                {
                    Snackbar.Add($"Error: {ex.Message}", Severity.Error);
                }
            }
        }
    }
}
