namespace LearnWebAPI.Services;

public class DialogService : IDialogService
{
    public async Task<bool> ConfirmAsync(string title, string message, string accept, string cancel)
    {
        var page = Application.Current?.Windows.FirstOrDefault()?.Page;
        if (page == null)
        {
            return false;
        }

        return await page.DisplayAlertAsync(title, message, accept, cancel);
    }
}
