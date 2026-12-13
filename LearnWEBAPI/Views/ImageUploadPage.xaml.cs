using LearnWebAPI.ViewModels;

namespace LearnWebAPI.Views;

public partial class ImageUploadPage : ContentPage
{
    public ImageUploadPage(ImageUploadViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
