using InventoryManagement.Shared.Models.DTOs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;
using Refit;
using InventoryManagement.Shared.Models;
using InventoryManagement.Web.Services.Interfaces;

namespace InventoryManagement.Web.Pages
{
    public partial class Products
    {
        [Inject] private IProductApi ProductApi { get; set; } = default!;
        [Inject] private ISnackbar Snackbar { get; set; } = default!;

        // Form state
        private Guid? Id { get; set; }
        private ProductCreateUpdateDto Model { get; set; } = new();
        private MudForm _form = default!;
        private bool _formIsValid;
        private bool _isSaving;
        private string _newOptionValue = "";

        // List state
        private MudTable<ProductListDto> _table = default!;
        private string _searchString = "";
        private CancellationTokenSource? _searchCts;

        protected override void OnInitialized()
        {
            ResetForm();
        }

        private async Task<TableData<ProductListDto>> ServerReload(TableState state, CancellationToken token)
        {
            try
            {
                var response = await ProductApi.GetProductsAsync(state.Page + 1, state.PageSize, _searchString);
                if (response.Success && response.Data != null)
                {
                    return new TableData<ProductListDto> { TotalItems = response.Data.TotalCount, Items = response.Data.Items };
                }
                return new TableData<ProductListDto> { TotalItems = 0, Items = new List<ProductListDto>() };
            }
            catch (Exception ex)
            {
                HandleError(ex, "loading products");
                return new TableData<ProductListDto> { TotalItems = 0, Items = new List<ProductListDto>() };
            }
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

        private async Task OnEdit(ProductListDto product)
        {
            try
            {
                Id = product.Id;
                var response = await ProductApi.GetProductByIdAsync(Id.Value);
                if (response.Success && response.Data != null)
                {
                    Model = response.Data;
                    StateHasChanged();
                }
            }
            catch (Exception ex)
            {
                HandleError(ex, "fetching product details");
            }
        }

        private void ResetForm()
        {
            Id = null;
            Model = new ProductCreateUpdateDto();
            GenerateCombinations(); // Ensure a default combination exists for simple products
            _form?.ResetAsync();
            StateHasChanged();
        }

        private async Task SaveProduct()
        {
            await _form.ValidateAsync();
            if (!_formIsValid)
            {
                Snackbar.Add("Please fill all required fields", Severity.Warning);
                return;
            }

            // Always ensure combinations are generated
            GenerateCombinations();

            _isSaving = true;
            try
            {
                var response = await ProductApi.SaveOrUpdateProductAsync(Model);
                if (response.Success)
                {
                    Snackbar.Add(response.Message ?? "Product saved successfully!", Severity.Success);
                    ResetForm();
                    await _table.ReloadServerData();
                }
            }
            catch (Exception ex)
            {
                HandleError(ex, "saving product");
            }
            finally
            {
                _isSaving = false;
            }
        }

        private async Task ToggleActive(ProductListDto product)
        {
            try
            {
                var response = await ProductApi.ToggleActiveAsync(product.Id);
                if (response.Success)
                {
                    await _table.ReloadServerData();
                }
            }
            catch (Exception ex)
            {
                HandleError(ex, "toggling status");
            }
        }

        private async Task ToggleFavourite(ProductListDto product)
        {
            try
            {
                var response = await ProductApi.ToggleFavouriteAsync(product.Id);
                if (response.Success)
                {
                    product.IsFavourite = !product.IsFavourite;
                    StateHasChanged();
                }
            }
            catch (Exception ex)
            {
                HandleError(ex, "toggling favourite");
            }
        }

        private void HandleError(Exception ex, string action)
        {
            if (ex is ApiException apiEx)
            {
                try
                {
                    // Try to parse the ServiceResponse from the content
                    var apiResponse = System.Text.Json.JsonSerializer.Deserialize<ServiceResponse<object>>(apiEx.Content!, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (apiResponse != null && !string.IsNullOrEmpty(apiResponse.Message))
                    {
                        Snackbar.Add(apiResponse.Message, Severity.Error);
                        return;
                    }
                }
                catch { /* Ignore parsing error and fall back to raw content */ }
                
                Snackbar.Add(apiEx.Content ?? apiEx.Message, Severity.Error);
            }
            else
            {
                Snackbar.Add($"Error {action}: {ex.Message}", Severity.Error);
            }
        }

        // Variant Logic
        private void AddVariant()
        {
            Model.Variants.Add(new VariantDto { Name = "" });
        }

        private void RemoveVariant(VariantDto variant)
        {
            Model.Variants.Remove(variant);
            GenerateCombinations();
        }

        private void RemoveCombination(CombinationDto combination)
        {
            Model.Combinations.Remove(combination);
            StateHasChanged();
        }

        private void AddOption(VariantDto variant)
        {
            if (!string.IsNullOrWhiteSpace(_newOptionValue))
            {
                if (!variant.Options.Any(o => o.Value == _newOptionValue))
                {
                    variant.Options.Add(new OptionDto { Id = Guid.NewGuid(), Value = _newOptionValue });
                    GenerateCombinations();
                }
                _newOptionValue = "";
            }
        }

        private void HandleOptionEnter(VariantDto variant, KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
            {
                AddOption(variant);
            }
        }

        private void RemoveOption(VariantDto variant, string value)
        {
            var option = variant.Options.FirstOrDefault(o => o.Value == value);
            if (option != null)
            {
                variant.Options.Remove(option);
                GenerateCombinations();
            }
        }

        private void GenerateCombinations()
        {
            if (!Model.Variants.Any() || Model.Variants.All(v => !v.Options.Any()))
            {
                // Simple product case: No variants or all variants have no options
                var existing = Model.Combinations.FirstOrDefault(c => c.OptionIds == null || c.OptionIds.Count == 0);
                if (existing == null)
                {
                    Model.Combinations = new List<CombinationDto>
                    {
                        new CombinationDto
                        {
                            DisplayName = "Main",
                            SKU = Model.ProductCode?.ToUpper() ?? "",
                            OptionIds = new List<Guid>(),
                            Rate = 0,
                            SellingPrice = 0
                        }
                    };
                }
                else
                {
                    // Update existing simple combination
                    existing.DisplayName = "Main";
                    existing.SKU = Model.ProductCode?.ToUpper() ?? "";
                    Model.Combinations = new List<CombinationDto> { existing };
                }
                return;
            }

            // Variant case: If we are transitioning from simple to variant, capture the simple prices as defaults
            decimal defaultRate = 0;
            decimal defaultPrice = 0;
            var simpleCombo = Model.Combinations.FirstOrDefault(c => c.OptionIds == null || c.OptionIds.Count == 0);
            if (simpleCombo != null)
            {
                defaultRate = simpleCombo.Rate;
                defaultPrice = simpleCombo.SellingPrice;
            }

            var currentCombinations = Model.Combinations.ToList();
            var newCombinations = new List<CombinationDto>();

            var variantOptions = Model.Variants.Select(v => v.Options.ToList()).ToList();
            var cartesian = GetCartesianProduct(variantOptions);

            foreach (var combinationOptions in cartesian)
            {
                var displayName = string.Join(" / ", combinationOptions.Select(o => o.Value));
                var optionIds = combinationOptions.Select(o => o.Id ?? Guid.Empty).ToList();

                var existing = currentCombinations.FirstOrDefault(c => c.OptionIds != null && c.OptionIds.OrderBy(id => id).SequenceEqual(optionIds.OrderBy(id => id)));

                if (existing != null)
                {
                    newCombinations.Add(existing);
                }
                else
                {
                    newCombinations.Add(new CombinationDto
                    {
                        DisplayName = displayName,
                        SKU = $"{Model.ProductCode}-{string.Join("-", combinationOptions.Select(o => o.Value))}".ToUpper(),
                        OptionIds = optionIds,
                        Rate = defaultRate, // Use simple product price as default
                        SellingPrice = defaultPrice // Use simple product price as default
                    });
                }
            }

            Model.Combinations = newCombinations;
        }

        private IEnumerable<IEnumerable<T>> GetCartesianProduct<T>(IEnumerable<IEnumerable<T>> sequences)
        {
            IEnumerable<IEnumerable<T>> emptyProduct = new[] { Enumerable.Empty<T>() };
            return sequences.Aggregate(
                emptyProduct,
                (accumulator, sequence) =>
                    from accseq in accumulator
                    from item in sequence
                    select accseq.Concat(new[] { item }));
        }
    }
}
