namespace WebVella.Erp.WebAssembly.Components;

public partial class WvLogin : WvBaseComponent
{
    private string _error = "";
    private string _returnUrl = "";

    protected override void OnInitialized()
    {
        base.OnInitialized();
        _returnUrl = NavigatorExt.GetStringFromQuery(Navigator, WasmConstants.ReturnUrlQuery);
        State = ComponentState.Content;
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            if (await ApiService.HasTokenAsync())
            {
                var returnUrl = NavigatorExt.GetStringFromQuery(Navigator, WasmConstants.ReturnUrlQuery, null);
                if (returnUrl is not null) Navigator.NavigateTo(returnUrl);
                else Navigator.NavigateTo("/");
            }

            await InvokeAsync(StateHasChanged);
        }
    }

    public async Task _loginBtnClick()
    {
        try
        {
            _error = "";
            await ApiService.LoginAsync(_returnUrl);
        }
        catch (Exception)
        {
            _error = "Невалидни данни";
        }
    }

}
