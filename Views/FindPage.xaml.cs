using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieApp.Views;

public partial class FindPage : ContentPage
{
    public FindPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        var MovieTemplate = new DataTemplate(typeof(TextCell));
        MovieTemplate.SetBinding(TextCell.TextProperty, "Title");
        MovieTemplate.SetBinding(TextCell.DetailProperty, "Rating");

        LstMovies.ItemTemplate = MovieTemplate;
        LstMovies.ItemsSource = App.MovieList.GetMovies();
    }
}