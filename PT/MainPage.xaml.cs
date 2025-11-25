using System.Collections.ObjectModel;

namespace PT;

public partial class MainPage : ContentPage
{
    public ObservableCollection<string> DogPhotos { get; set; }

    public MainPage()
    {
        InitializeComponent();

        // Populate with dummy dog images
        DogPhotos = new ObservableCollection<string>
        {
            "image1.jpeg",
            "image2.jpg",
            "image3.jpg",
            "image4.png",
            "image5.jpeg",
            "image6.jpeg",
            "image7.jpeg",
            "image8.jpg",
            "image9.jpg"
        };

        // Bind the data to the CollectionView
        PhotoGallery.ItemsSource = DogPhotos;
    }

}
