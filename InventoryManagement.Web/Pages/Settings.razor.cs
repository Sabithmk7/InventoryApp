using InventoryManagement.Shared.Models.DTOs;
using InventoryManagement.Web.Services.Interfaces;
using InventoryManagement.Web.Components;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InventoryManagement.Web.Pages
{
    public partial class Settings
    {
        [Inject] private ISettingsApi SettingsApi { get; set; } = default!;
        [Inject] private ISnackbar Snackbar { get; set; } = default!;
        [Inject] private IDialogService DialogService { get; set; } = default!;

        private List<NumberingSetupDto> _setups = new();

        protected override async Task OnInitializedAsync()
        {
            await LoadSetups();
        }

        private async Task LoadSetups()
        {
            var response = await SettingsApi.GetNumberingSetupsAsync();
            if (response.Success)
            {
                _setups = response.Data;
            }
        }

        private async Task OnEdit(NumberingSetupDto setup)
        {
            var parameters = new DialogParameters { ["Model"] = new NumberingSetupDto 
            {
                Id = setup.Id,
                DocumentType = setup.DocumentType,
                Prefix = setup.Prefix,
                Suffix = setup.Suffix,
                Separator = setup.Separator,
                CurrentNumber = setup.CurrentNumber,
                Padding = setup.Padding
            }};
            var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Small, FullWidth = true };

            var dialog = await DialogService.ShowAsync<NumberingSetupDialog>("Edit Numbering Setup", parameters, options);
            var result = await dialog.Result;

            if (result != null && !result.Canceled)
            {
                await LoadSetups();
            }
        }
    }
}
