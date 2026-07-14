using Clinic.Client.Components;
using Clinic.Shared.Abstractions;
using Clinic.Shared.Routes;
using Clinic.Sdk.Server.Shared.Authorization;
using Clinic.Shared.DTOs.Products;
using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using System;

namespace Clinic.Client.Pages;

public partial class Home : AppComponentBase
{
    [Inject] private IProductService ProductService { get; set; } = default!;
    [Inject] private IStoreContext StoreContext { get; set; } = default!;

    private readonly List<BreadcrumbItem> _breadcrumbs =
    [
        new("صفحه اصلی", href: ClientRoutes.Home.Index, icon: Icons.Material.Filled.Home)
    ];

    protected bool _isInitialized;
    protected bool _loading = true;
    protected Guid? _singleProductId;
    protected string? _singleProductName;
    protected string? _singleProductUnit;
    protected bool _isSingleProductMode;

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();

        var storeId = StoreContext.GetStoreId();
        if (storeId.HasValue && User is not null && User.Identity is not null && User.Identity.IsAuthenticated)
        {
            var isOwnerOrAdmin = User.IsInRole(BuiltinRoles.Owner) || User.IsInRole(BuiltinRoles.Administrators);
            
            var products = await SendRequestAsync<IProductService, List<GetProductResponse>>(
                action: (s, ct) => s.GetListAsync(ct),
                cancelPrevious: false);

            if (products != null)
            {
                if (products.Count == 0 && isOwnerOrAdmin)
                {
                    Navigation.NavigateTo(ClientRoutes.Stores.Setup);
                    return;
                }

                if (products.Count == 1)
                {
                    _isSingleProductMode = true;
                    _singleProductId = products[0].Id;
                    _singleProductName = products[0].Name;
                    _singleProductUnit = products[0].Unit;
                }
            }
            _isInitialized = true;
        }
        _loading = false;
    }
}